using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders
{
    public interface IOrderStatusHistoryRepository : IBaseRepository<OrderStatusHistory>
    {
        Task<List<OrderStatusHistory>> GetOrderStatusHistoriesByOrderIdAsync(int orderId);
    }
}
