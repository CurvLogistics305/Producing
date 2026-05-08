using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Orders
{
    public class OrderStatusHistoryRepository(ApplicationDbContext context) : BaseRepository<OrderStatusHistory>(context), IOrderStatusHistoryRepository
    {
        public async Task<List<OrderStatusHistory>> GetOrderStatusHistoriesByOrderIdAsync(int orderId)
        {
            return await _context.OrderStatusHistories
                .Include(x => x.OrderStatus)
                .Include(x => x.CreatedBy)
                .Include(x => x.UpdatedBy)
                .Where(x => x.OrderId == orderId)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }
    }
}
