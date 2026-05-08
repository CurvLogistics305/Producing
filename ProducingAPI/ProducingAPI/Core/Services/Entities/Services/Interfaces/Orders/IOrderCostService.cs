using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderCost;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders
{
    public interface IOrderCostService
    {
        Task CreateOrderCostAsync(CreateOrderCostDto orderCostDto);
        Task DeleteOrderCostAsync(int orderId, int costId);
        Task<List<GetOrderCostDto>> GetAllOrderCostsAsync();
        Task<List<int>> GetCostIdsByOrderIdAsync(int orderId);
        Task<List<int>> GetOrderIdsByCostIdAsync(int costId);
    }
}
