using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments
{
    public interface IFeeRepository : IBaseRepository<Fee>
    {
        //Additional
        Task<List<Fee>> GetByPaymentIdAsync(int paymentId);
    }
}
