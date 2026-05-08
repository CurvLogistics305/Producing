using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Orders
{
    public class OrderStatusRepository(ApplicationDbContext context) : BaseRepository<OrderStatus>(context), IOrderStatusRepository
    {
        public Task<bool> ExistsAsync(Expression<Func<OrderStatus, bool>> predicate)
        {
            return _context.OrderStatuses.AnyAsync(predicate);
        }
    }
}
