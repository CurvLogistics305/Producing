using Serilog;
using System.Text.Json;

namespace ProducingAPI.Middlewares
{
    public class ExceptionMiddleware(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;
        private readonly Serilog.ILogger _logger = Log.ForContext<ExceptionMiddleware>();

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                var correlationId = context.Items["CorrelationId"]?.ToString() ?? Guid.NewGuid().ToString();
                context.Response.ContentType = "application/json";

                int statusCode = ex switch
                {
                    ArgumentException        => StatusCodes.Status400BadRequest,
                    InvalidOperationException => StatusCodes.Status422UnprocessableEntity,
                    _                        => StatusCodes.Status500InternalServerError
                };

                context.Response.StatusCode = statusCode;

                var errorDetails = new ErrorDetails
                {
                    StatusCode = statusCode,
                    Message = statusCode is 400 or 422
                        ? ex.Message
                        : "Internal Server Error. Please try again later.",
                    CorrelationId = correlationId
                };

                _logger.Error(ex,
                    "Exception caught in middleware - Type: {ExceptionType}, StatusCode: {StatusCode}, CorrelationId: {CorrelationId}",
                    ex.GetType().Name,
                    statusCode,
                    correlationId
                );

                var json = JsonSerializer.Serialize(errorDetails);
                await context.Response.WriteAsync(json);
            }
        }
    }

    public class ErrorDetails
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public string CorrelationId { get; set; }
    }
}

//V1
//namespace ProducingAPI.Middlewares
//{
//    public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
//    {
//        private readonly RequestDelegate _next = next;
//        private readonly ILogger<ExceptionMiddleware> _logger = logger;

//        public async Task InvokeAsync(HttpContext context)
//        {
//            try
//            {
//                await _next(context);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError($"Something went wrong: {ex.Message}");
//                await HandleExceptionAsync(context, ex);
//            }
//        }

//        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
//        {
//            context.Response.ContentType = "application/json";

//            if (ex is ArgumentException)
//            {
//                context.Response.StatusCode = StatusCodes.Status400BadRequest;
//                return context.Response.WriteAsync(new ErrorDetails
//                {
//                    StatusCode = context.Response.StatusCode,
//                    Message = ex.Message
//                }.ToString());
//            }

//            // Handle other exceptions...
//            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
//            return context.Response.WriteAsync(new ErrorDetails
//            {
//                StatusCode = context.Response.StatusCode,
//                Message = "Internal Server Error. Please try again later."
//            }.ToString());
//        }
//    }

//    public class ErrorDetails
//    {
//        public int StatusCode { get; set; }
//        public string Message { get; set; }

//        public override string ToString()
//        {
//            return JsonSerializer.Serialize(this);
//        }
//    }
//}
