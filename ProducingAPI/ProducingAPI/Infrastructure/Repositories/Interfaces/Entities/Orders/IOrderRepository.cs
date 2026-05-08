using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderSummary;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        Task<List<Order>> SearchAsync(string query, int take = 5);
        Task<List<Order>> GetOrdersByCustomerIdAsync(int customerId);
        //Task<List<Order>> GetOrdersByParentOrderIdAsync(int parentOrderId);
        //Task<List<GetParentOrderDto>> GetParentOrdersAsync();
        Task<PaginatedResult<GetOrderDto>> GetOrdersPaginatedAsync(OrderQueryParameters parameters);

        Task<GetOrderDto?> GetOrderDetailsByIdAsync(int orderId);

        Task<int> CreateCompleteAsync(CreateCompleteOrderCommand command);
        Task<bool> LegacyPoExistsAsync(int legacyPo);

        Task<List<GetOrderDto>> GetOrdersByStatusAsync(int statusId);

        Task<int> GetOrderCountByStatusAsync(int statusId);

        //Accounting Oriented

        //Navigator
        Task<OrderSummaryDto> GetSummaryByPOAsync(int poNumber);
        Task<int?> GetNextPOAsync(int currentPo);
        Task<int?> GetPreviousPOAsync(int currentPo);
        Task<int> GetMaxPOAsync();
        Task<int> GetMinPOAsync();

        //LEGACY Navigator
        Task<OrderSummaryDto> GetSummaryByLegacyPOAsync(int legacyPo, string? scopedUserId = null);
        Task<int?> GetNextLegacyPOAsync(int currentLegacyPo, string? scopedUserId = null);
        Task<int?> GetPreviousLegacyPOAsync(int currentLegacyPoPo, string? scopedUserId = null);
        Task<int> GetMaxLegacyPOAsync(string? scopedUserId = null);
        Task<int> GetMinLegacyPOAsync(string? scopedUserId = null);

        //Documentation
        Task<Order> GetOrderWithAllDetails(int orderId);

        //Accounting
        Task UpdateOrderReceivableAsync(int orderId, bool isReceived, string? receivedCheckNumber, DateTime? receivedDate, decimal? receivedDiscount);
        Task<List<Order>> GetOrdersByIdsAsync(List<int> ids);
        Task BatchUpdateReceivablesAsync(List<Order> orders, List<Payment> payments);

        // Salesperson analytics
        Task<int> CountByCreatedByAsync(string userId);
        Task<int> CountByShareUserAsync(string userId);
        Task<PaginatedResult<SalesPersonOrderRowDto>> GetSalesPersonOrdersPagedAsync(SalesPersonOrderQueryParameters p);
        Task<List<SalesPersonTeamStatsDto>> GetOrderStatusCountsByCreatedByAsync();
    }
}
