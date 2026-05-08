using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Payments
{
    public class AllowedCurrencyRepository(ApplicationDbContext context) : BaseRepository<AllowedCurrency>(context), IAllowedCurrencyRepository
    {
    }
}
