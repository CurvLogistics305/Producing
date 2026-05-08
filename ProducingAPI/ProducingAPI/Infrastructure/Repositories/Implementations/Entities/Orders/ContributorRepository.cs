using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Orders;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Orders
{
    public class ContributorRepository(ApplicationDbContext context) : BaseRepository<Contributor>(context), IContributorRepository
    {
    }
}
