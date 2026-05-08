using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderSummary;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Orders
{
    public interface IOrderService
    {
        Task<List<SearchItemDto>> SearchAsync(string query);
        Task<PaginatedResult<GetOrderDto>> GetOrdersPaginatedAsync(OrderQueryParameters parameters);
        Task<List<GetOrderDto>> GetAllOrdersAsync();//NOTE: IGNORE
        Task<GetOrderDto> GetOrderByIdAsync(int orderId);
        //Task<int> CreateOrderAsync(CreateOrderDto orderDto);

        Task UpdateOrderAsync(int orderId, UpdateOrderDto orderDto);
        Task UpdateCompleteOrderAsync(int orderId, UpdateCompleteOrderDto dto);

        Task DeleteOrderAsync(int orderId, string updatedByUserId);

        Task<List<GetOrderDto>> GetOrdersByCustomerIdAsync(int customerId);
        //Task<List<GetOrderDto>> GetOrdersByParentOrderIdAsync(int parentOrderId);

        //Task UpdateOrderStatusAsync(int orderId, int newStatusId, string updatedByUserId);
        Task UpdateOrderStatusAsync(int orderId, int newStatusId, string updatedByUserId, string? comment);

        //Task<List<GetParentOrderDto>> GetParentOrdersAsync();

        Task UpdateOrderTransportationIdAsync(int orderId, int transportationId);

        Task<int> CreateCompleteOrderAsync(CreateCompleteOrderDto dto);
        Task<LegacyPoAvailabilityDto> CheckLegacyPoAvailabilityAsync(int legacyPo);

        Task<List<GetOrderDto>> GetOrdersByStatusAsync(int statusId);

        Task<int> GetOrderCountByStatusAsync(int statusId);

        //Accounting Oriented

        //Navigator
        Task<OrderNavigationResponse> GetNavigationForPOAsync(int po);
        Task<OrderNavigationResponse?> GetPreviousFromPOAsync(int currentPo);
        Task<OrderNavigationResponse?> GetNextFromPOAsync(int currentPo);
        
        //LEGACY Navigator
        Task<OrderNavigationResponse> GetNavigationForLegacyPOAsync(int legacyPo, string? scopedUserId = null);
        Task<OrderNavigationResponse?> GetPreviousFromLegacyPOAsync(int currentLegacyPo, string? scopedUserId = null);
        Task<OrderNavigationResponse?> GetNextFromLegacyPOAsync(int currentLegacyPo, string? scopedUserId = null);

        Task<int> GetMaxLegacyPOAsync(string? scopedUserId = null);
        Task<int> GetMinLegacyPOAsync(string? scopedUserId = null);

        // Accounting
        //Task<List<ReceivableFlatDto>> GetReceivablesFlatAsync();
        Task UpdateReceivableRowAsync(int orderId, UpdateReceivableRowDto dto);
        Task BatchReceiveCustomerAsync(BatchReceiveCustomerDto dto);

        // Salesperson analytics
        Task<int> CountByCreatedByAsync(string userId);
        Task<int> CountByShareUserAsync(string userId);
        Task<PaginatedResult<SalesPersonOrderRowDto>> GetSalesPersonOrdersPagedAsync(SalesPersonOrderQueryParameters p);
        Task<List<SalesPersonTeamStatsDto>> GetOrderStatusCountsByCreatedByAsync();
    }
}
