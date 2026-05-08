using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders
{
    public interface IOrderCostRepository : IBaseRepository<OrderCost>
    {
        Task CreateOrderCostAsync(OrderCost orderCost);
        Task DeleteOrderCostAsync(int orderId, int costId);
        Task<List<OrderCost>> GetAllOrderCostsAsync();
        Task<List<OrderCost>> GetCostsByOrderIdAsync(int orderId);
        Task<OrderCost> GetOrderCostAsync(int orderId, int costId);
        Task<List<OrderCost>> GetOrdersByCostIdAsync(int costId);
    }
}
