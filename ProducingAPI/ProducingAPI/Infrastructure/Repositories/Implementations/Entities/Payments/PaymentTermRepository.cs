using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Payments
{
    public class PaymentTermRepository(ApplicationDbContext context) : BaseRepository<PaymentTerm>(context), IPaymentTermRepository
    {
    }
}
