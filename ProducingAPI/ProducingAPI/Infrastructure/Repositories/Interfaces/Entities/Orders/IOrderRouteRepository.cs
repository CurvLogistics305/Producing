using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders
{
    public interface IOrderRouteRepository : IBaseRepository<OrderRoute>
    {
        Task CreateOrderRouteAsync(OrderRoute orderRoute);
        Task DeleteOrderRouteAsync(int orderId, int routeId);
        Task<List<OrderRoute>> GetAllOrderRoutesAsync();
        Task<OrderRoute> GetOrderRouteAsync(int orderId, int routeId);
        Task<List<OrderRoute>> GetOrdersByRouteIdAsync(int routeId);
        Task<List<OrderRoute>> GetRoutesByOrderIdAsync(int orderId);
    }
}
