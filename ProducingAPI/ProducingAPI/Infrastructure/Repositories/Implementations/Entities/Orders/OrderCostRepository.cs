using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Orders
{
    public class OrderCostRepository(ApplicationDbContext context) : BaseRepository<OrderCost>(context), IOrderCostRepository
    {
        public async Task CreateOrderCostAsync(OrderCost orderCost)
        {
            _context.OrderCosts.Add(orderCost);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOrderCostAsync(int orderId, int costId)
        {
            var orderCost = await GetOrderCostAsync(orderId, costId);

            if (orderCost != null)
            {
                _context.OrderCosts.Remove(orderCost);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<OrderCost>> GetAllOrderCostsAsync()
        {
            return await _context.OrderCosts
                .Include(oc => oc.Order)
                .Include(oc => oc.Cost)
                .ToListAsync();
        }

        public async Task<OrderCost> GetOrderCostAsync(int orderId, int costId)
        {
            return await _context.OrderCosts
                .Include(oc => oc.Order)
                .Include(oc => oc.Cost)
                .FirstOrDefaultAsync(oc => oc.OrderId == orderId && oc.CostId == costId);
        }

        public async Task<List<OrderCost>> GetCostsByOrderIdAsync(int orderId)
        {
            return await _context.OrderCosts
                .Include(oc => oc.Cost)
                .Where(oc => oc.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<List<OrderCost>> GetOrdersByCostIdAsync(int costId)
        {
            return await _context.OrderCosts
                .Include(oc => oc.Order)
                .Where(oc => oc.CostId == costId)
                .ToListAsync();
        }
    }
}
