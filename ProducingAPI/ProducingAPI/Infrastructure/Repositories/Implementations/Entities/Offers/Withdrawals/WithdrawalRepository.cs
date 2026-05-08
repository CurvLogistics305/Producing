using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Withdrawals;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers.Withdrawals;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Offers.Withdrawals
{
    public class WithdrawalRepository(ApplicationDbContext context) : BaseRepository<Withdrawal>(context), IWithdrawalRepository
    {
    }
}
