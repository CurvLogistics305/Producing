using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Customers;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Customers
{
    public class CommissionUserRepository(ApplicationDbContext context) : BaseRepository<CommissionUser>(context), ICommissionUserRepository
    {
    }
}
