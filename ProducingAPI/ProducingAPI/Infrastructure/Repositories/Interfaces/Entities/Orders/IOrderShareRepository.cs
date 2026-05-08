using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Orders
{
    public interface IOrderShareRepository : IBaseRepository<OrderShare>
    {
        Task CreateOrderSharesAsync(List<OrderShare> orderShares);

        Task DeleteByOrderIdAsync(int orderId);

        Task<List<OrderShare>> GetByOrderIdAsync(int orderId);

        Task<List<OrderShare>> GetByUserIdAsync(string userId);

        Task ReplaceOrderSharesAsync(int orderId, List<OrderShare> newShares);
    }
}
