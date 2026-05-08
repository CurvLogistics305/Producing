using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments
{
    public interface IPaymentTermRepository : IBaseRepository<PaymentTerm>
    {
        // Additional methods specific to PaymentTerm can be added here
    }
}
