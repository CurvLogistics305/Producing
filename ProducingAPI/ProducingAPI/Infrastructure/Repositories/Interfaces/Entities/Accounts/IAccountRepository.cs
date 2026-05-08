using ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Accounts
{
    public interface IAccountRepository : IBaseRepository<Account>
    {
    }
}
