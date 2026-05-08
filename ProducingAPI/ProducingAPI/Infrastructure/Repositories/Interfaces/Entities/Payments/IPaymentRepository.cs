using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Payments
{
    public interface IPaymentRepository : IBaseRepository<Payment>
    {
        Task<List<Payment>> GetByOrderProductIdAsync(int orderProductId);
        Task AddPaymentAsync(Payment payment);
        Task ReassignOrderProductAsync(int oldOrderProductId, int newOrderProductId);
    }
}
