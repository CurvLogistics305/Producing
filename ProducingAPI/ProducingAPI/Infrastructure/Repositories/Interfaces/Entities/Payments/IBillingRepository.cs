using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments
{
    public interface IBillingRepository : IBaseRepository<Billing>
    {
        Task<ICollection<int>> GetBillingIdsByCustomerIdAsync(int customerId);
        Task<List<Billing>> GetBillingsByCustomerIdAsync(int customerId);
    }
}
