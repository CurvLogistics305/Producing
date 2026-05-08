using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders
{
    public interface IOrderAuditLogRepository : IBaseRepository<OrderAuditLog>
    {
        Task<List<OrderAuditLog>> GetByOrderIdAsync(int orderId);
    }
}
