using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatusHistory;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders
{
    public interface IOrderStatusHistoryService
    {
        Task<int> CreateOrderStatusHistoryAsync(CreateOrderStatusHistoryDto orderStatusHistoryDto);
        Task DeleteOrderStatusHistoryAsync(int orderStatusHistoryId);
        Task<GetOrderStatusHistoryDto> GetOrderStatusHistoryByIdAsync(int orderStatusHistoryId);
        Task<List<GetOrderStatusHistoryDto>> GetOrderStatusHistoryByOrderIdAsync(int orderId);
        Task UpdateOrderStatusHistoryAsync(int orderStatusHistoryId, UpdateOrderStatusHistoryDto orderStatusHistoryDto);
    }
}
