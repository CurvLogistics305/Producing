using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Carriers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;

namespace ProducingAPI.Core.Services.GlobalSearch
{
    public class GlobalSearchService(
        IServiceScopeFactory scopeFactory,
        ILogger<GlobalSearchService> logger) : IGlobalSearchService
    {
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
        private readonly ILogger<GlobalSearchService> _logger = logger;

        public async Task<GlobalSearchResultDto> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new GlobalSearchResultDto();

            query = query.Trim();

            var customersTask = SearchInScope<ICustomerService>(s => s.SearchAsync(query));
            var ordersTask    = SearchInScope<IOrderService>(s => s.SearchAsync(query));
            var carriersTask  = SearchInScope<ICarrierService>(s => s.SearchAsync(query));
            var productsTask  = SearchInScope<IProductService>(s => s.SearchAsync(query));
            var contactsTask  = SearchInScope<IContactInfoService>(s => s.SearchAsync(query));
            var documentsTask = SearchInScope<IDocumentService>(s => s.SearchAsync(query));

            await Task.WhenAll(customersTask, ordersTask, carriersTask, productsTask, contactsTask, documentsTask);

            return new GlobalSearchResultDto
            {
                Customers = customersTask.Result,
                Orders    = ordersTask.Result,
                Carriers  = carriersTask.Result,
                Products  = productsTask.Result,
                Contacts  = contactsTask.Result,
                Documents = documentsTask.Result
            };
        }

        private async Task<List<SearchItemDto>> SearchInScope<TService>(
            Func<TService, Task<List<SearchItemDto>>> operation)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var service = scope.ServiceProvider.GetRequiredService<TService>();
                return await operation(service);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Global search failed for {Service}", typeof(TService).Name);
                return [];
            }
        }
    }
}
