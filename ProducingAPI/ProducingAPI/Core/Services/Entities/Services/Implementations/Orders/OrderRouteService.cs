using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderRoute;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;

namespace ProducingAPI.Core.Services.Entities.Implementations.Orders
{
    public class OrderRouteService(
                IOrderRouteRepository orderRouteRepository
                ) : IOrderRouteService
    {
        private readonly IOrderRouteRepository _orderRouteRepository = orderRouteRepository;

        public async Task<List<GetOrderRouteDto>> GetAllOrderRoutesAsync()
        {
            var orderRoutes = await _orderRouteRepository.GetAllOrderRoutesAsync();

            return [.. orderRoutes.Select(or => new GetOrderRouteDto
            {
                OrderRouteId = or.OrderRouteId,
                OrderId = or.OrderId,
                RouteId = or.RouteId
            })];
        }

        public async Task<List<int>> GetOrderIdsByRouteIdAsync(int routeId)
        {
            var orderRoutes = await _orderRouteRepository.GetOrdersByRouteIdAsync(routeId);
            return [.. orderRoutes.Select(or => or.OrderId)];
        }

        public async Task<List<int>> GetRouteIdsByOrderIdAsync(int orderId)
        {
            var orderRoutes = await _orderRouteRepository.GetRoutesByOrderIdAsync(orderId);
            return [.. orderRoutes.Select(or => or.RouteId)];
        }

        public async Task CreateOrderRouteAsync(CreateOrderRouteDto orderRouteDto)
        {
            var orderRoute = new OrderRoute
            {
                OrderId = orderRouteDto.OrderId,
                RouteId = orderRouteDto.RouteId
            };

            await _orderRouteRepository.CreateOrderRouteAsync(orderRoute);
        }

        public async Task DeleteOrderRouteAsync(int orderId, int routeId)
        {
            await _orderRouteRepository.DeleteOrderRouteAsync(orderId, routeId);
        }
    }
}
