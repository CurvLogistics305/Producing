using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderRoute;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Orders
{
    public interface IOrderRouteService
    {
        Task CreateOrderRouteAsync(CreateOrderRouteDto orderRouteDto);
        Task DeleteOrderRouteAsync(int orderId, int routeId);
        Task<List<GetOrderRouteDto>> GetAllOrderRoutesAsync();
        Task<List<int>> GetOrderIdsByRouteIdAsync(int routeId);
        Task<List<int>> GetRouteIdsByOrderIdAsync(int orderId);
    }
}
