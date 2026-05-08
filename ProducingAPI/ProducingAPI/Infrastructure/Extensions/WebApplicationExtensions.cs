using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Counters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers.CustomerCredit;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Database;

namespace ProducingAPI.Infrastructure.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication RunMigrations(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var orderStatusService = scope.ServiceProvider.GetRequiredService<IOrderStatusService>();
            var productStatusService = scope.ServiceProvider.GetRequiredService<IProductStatusService>();
            var productCategoryService = scope.ServiceProvider.GetRequiredService<ICategoryService>();
            var countryService = scope.ServiceProvider.GetRequiredService<ICountryService>();
            var customerRolesService = scope.ServiceProvider.GetRequiredService<ICustomerRoleService>();
            var customerCreditStatusService = scope.ServiceProvider.GetRequiredService<ICustomerCreditStatusService>();
            var counterService = scope.ServiceProvider.GetRequiredService<ICounterService>();

            context.Database.Migrate();
            context.Database.EnsureCreated();

            //Seed Order Statuses
            orderStatusService.SeedDefaultOrderStatusesAsync().GetAwaiter().GetResult();

            //Seed Product Statuses
            productStatusService.SeedDefaultProductStatusesAsync().GetAwaiter().GetResult();

            //Seed Product Categories
            //NOTE: Not needed
            //productCategoryService.SeedDefaultCategoriesAsync().GetAwaiter().GetResult();

            // Seed Countries
            countryService.SeedDefaultCountriesAsync().GetAwaiter().GetResult();

            //Seed Customer Roles
            customerRolesService.SeedDefaultCustomerRolesAsync().GetAwaiter().GetResult();

            //Seed Customer Credit Statuses
            customerCreditStatusService.SeedDefaultCustomerCreditStatusesAsync().GetAwaiter().GetResult();

            // Initialize PO Counter with seed = 2600 (or whatever you want)
            counterService.InitializePOCounterIfNeededAsync(2900).GetAwaiter().GetResult();

            return app;
        }
    }
}
