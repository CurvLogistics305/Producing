using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Accounts;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Accounts
{
    public class AccountDetailRepository(ApplicationDbContext context) : BaseRepository<AccountDetail>(context), IAccountDetailRepository
    {
    }
}
