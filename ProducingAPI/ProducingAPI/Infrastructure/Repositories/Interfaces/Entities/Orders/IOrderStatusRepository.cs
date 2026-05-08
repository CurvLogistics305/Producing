using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders
{
    public interface IOrderStatusRepository : IBaseRepository<OrderStatus>
    {
        Task<bool> ExistsAsync(Expression<Func<OrderStatus, bool>> predicate);
    }
}
