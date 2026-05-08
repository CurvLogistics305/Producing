using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Orders
{
    public class OrderRouteRepository(ApplicationDbContext context) : BaseRepository<OrderRoute>(context), IOrderRouteRepository
    {
        public async Task CreateOrderRouteAsync(OrderRoute orderRoute)
        {
            _context.OrderRoutes.Add(orderRoute);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderRouteAsync(int orderId, int routeId)
        {
            var orderRoute = await GetOrderRouteAsync(orderId, routeId);

            if (orderRoute != null)
            {
                _context.OrderRoutes.Remove(orderRoute);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<OrderRoute>> GetAllOrderRoutesAsync()
        {
            return await _context.OrderRoutes
                .Include(or => or.Order)
                .Include(or => or.Route)
                .ToListAsync();
        }

        public async Task<OrderRoute> GetOrderRouteAsync(int orderId, int routeId)
        {
            return await _context.OrderRoutes
                .Include(or => or.Order)
                .Include(or => or.Route)
                .FirstOrDefaultAsync(or => or.OrderId == orderId && or.RouteId == routeId);
        }

        public async Task<List<OrderRoute>> GetRoutesByOrderIdAsync(int orderId)
        {
            return await _context.OrderRoutes
                .Include(or => or.Route)
                .Where(or => or.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<List<OrderRoute>> GetOrdersByRouteIdAsync(int routeId)
        {
            return await _context.OrderRoutes
                .Include(or => or.Order)
                .Where(or => or.RouteId == routeId)
                .ToListAsync();
        }
    }
}
