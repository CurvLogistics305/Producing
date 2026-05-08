using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using ProducingAPI.Configuration;
using ProducingAPI.Core.Domain.Models;
using ProducingAPI.Hubs;
using ProducingAPI.Infrastructure.Extensions;
using ProducingAPI.Middlewares;
using QuestPDF.Infrastructure;
using Serilog;
using Serilog.Formatting.Json;
using Serilog.Sinks.Seq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProducingAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure the application to load environment-specific settings
            ConfigureAppConfiguration(builder);

            ConfigureServices(builder.Services, builder.Configuration);

            // Add logging
            //builder.Logging.ClearProviders();
            //builder.Logging.AddConsole();
            var logFilePath = builder.Configuration["LoggingPaths:LocalLogPath"] ?? "/app/logs/log-.json";

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(builder.Configuration)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
                .WriteTo.Console()
                .WriteTo.File(
                    //path: "/app/logs/log-.json",
                    path: logFilePath,
                    rollingInterval: RollingInterval.Day,
                    fileSizeLimitBytes: 10_000_000,
                    retainedFileCountLimit: 10,
                    shared: true,
                    flushToDiskInterval: TimeSpan.FromSeconds(1),
                    formatter: new JsonFormatter())
                .WriteTo.Seq("http://seq-logging:80")
                .CreateLogger();

            builder.Host.UseSerilog();

            QuestPDF.Settings.License = LicenseType.Community;

            var app = builder.Build();
            app.RunMigrations();

            ConfigureApp(app);

            app.Run();
        }

        private static void ConfigureAppConfiguration(WebApplicationBuilder builder)
        {
            var environment = builder.Environment.EnvironmentName;

            // Load the appsettings.json first
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                                 .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true);

            // If the environment is "Local", load appsettings.Local.json
            if (environment == "Local")
                builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

            builder.Configuration.AddEnvironmentVariables();
        }

        private static void ConfigureServices(IServiceCollection services, ConfigurationManager configuration)
        {
            services.Configure<Jwt>(configuration.GetSection("Jwt"));
            //services.Configure<FileStorageOptions>(configuration.GetSection("FileStorage"));
            services.Configure<QuickBooksConfig>(configuration.GetSection("QuickBooks"));
            services.AddInfrastructure(configuration);
            services.AddHttpClientServices(configuration);

            services.AddAntiforgery(options =>
            {
                options.HeaderName = "X-CSRF-TOKEN";
            });

            services.AddJwtAuthentication(configuration);
            services.AddSwagger();
            services.AddCustomCors(configuration);

            //FileService
            services.AddFileService(configuration);

            //SignalR
            services.AddSignalR(options =>
            {
                options.MaximumReceiveMessageSize = 10 * 1024 * 1024; // 10 MB, adjust as needed
            });

            services.AddControllers()
                    .AddJsonOptions(options =>
                    {
                        options.JsonSerializerOptions.ReferenceHandler =
                            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;

                        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;

                        //options.JsonSerializerOptions.Converters.Add(new UtcDateTimeConverter());

                        options.JsonSerializerOptions.Converters.Add(new UtcNullableDateTimeConverter());
                    });

            services.AddDistributedMemoryCache(); // Use distributed memory cache for session

            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // Set session timeout
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Swagger configuration
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "ProducingAPI", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please insert JWT with Bearer into field",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }});
            });
        }

        private static void ConfigureApp(WebApplication app)
        {
            if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local"))
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //Priority
            app.UseMiddleware<RequestLoggingMiddleware>();

            app.UseCors("AllowSpecificOrigins");
            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseSession();

            app.UseAuthentication();

            //app.UseMiddleware<JwtMiddleware>();
            app.UseMiddleware<ExceptionMiddleware>();

            app.UseAuthorization();

            // Dynamically configure static file serving
            string storagePath = app.Configuration.GetValue<string>("FileStorage:StoragePath");

            if (!string.IsNullOrEmpty(storagePath))
                app.UseStaticFiles(new StaticFileOptions
                {
                    FileProvider = new PhysicalFileProvider(storagePath),
                    RequestPath = "/storage/appfiles"
                });
            else
                Console.WriteLine("Warning: FileStorage:StoragePath is not configured.");

            app.MapControllers();

            //SignalR Hubs
            app.MapHub<LoadHub>("/hubs/load");
            app.MapHub<OrderHub>("/hubs/order");
            app.MapHub<ChatHub>("/hubs/chat");
        }
    }

    //public sealed class UtcDateTimeConverter : JsonConverter<DateTime>
    //{
    //    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    //    {
    //        var value = reader.GetString();
    //        return DateTime.SpecifyKind(DateTime.Parse(value!), DateTimeKind.Utc);
    //    }

    //    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    //    {
    //        writer.WriteStringValue(value.ToUniversalTime().ToString("O"));
    //    }
    //}
    public sealed class UtcNullableDateTimeConverter : JsonConverter<DateTime?>
    {
        public override DateTime? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var value = reader.GetString();

            if (string.IsNullOrWhiteSpace(value))
                return null;

            var parsed = DateTime.Parse(value);
            return DateTime.SpecifyKind(parsed, DateTimeKind.Utc);
        }

        public override void Write(Utf8JsonWriter writer, DateTime? value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStringValue(value.Value.ToUniversalTime().ToString("O"));
        }
    }
}
