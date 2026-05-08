using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Orders
{
    public class OrderAuditLogRepository(ApplicationDbContext context) : BaseRepository<OrderAuditLog>(context), IOrderAuditLogRepository
    {
        public async Task<List<OrderAuditLog>> GetByOrderIdAsync(int orderId)
        {
            return await _context.OrderAuditLogs
                .Include(x => x.User)
                .Where(x => x.OrderId == orderId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }
    }
}
