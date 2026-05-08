using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Orders
{
    public class OrderShareRepository(ApplicationDbContext context)
        : BaseRepository<OrderShare>(context), IOrderShareRepository
    {
        public async Task CreateOrderSharesAsync(List<OrderShare> orderShares)
        {
            await _context.OrderShares.AddRangeAsync(orderShares);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteByOrderIdAsync(int orderId)
        {
            var entities = await _context.OrderShares
                .Where(os => os.OrderId == orderId)
                .ToListAsync();

            if (entities.Count == 0) return;

            _context.OrderShares.RemoveRange(entities);
            await _context.SaveChangesAsync();
        }

        public async Task<List<OrderShare>> GetByOrderIdAsync(int orderId)
        {
            return await _context.OrderShares
                .Include(os => os.User)
                .Where(os => os.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<List<OrderShare>> GetByUserIdAsync(string userId)
        {
            return await _context.OrderShares
                .Include(os => os.Order)
                .Where(os => os.UserId == userId)
                .ToListAsync();
        }

        public async Task ReplaceOrderSharesAsync(int orderId, List<OrderShare> newShares)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var existing = await _context.OrderShares
                    .Where(os => os.OrderId == orderId)
                    .ToListAsync();

                if (existing.Count > 0)
                    _context.OrderShares.RemoveRange(existing);

                if (newShares.Count > 0)
                    await _context.OrderShares.AddRangeAsync(newShares);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
