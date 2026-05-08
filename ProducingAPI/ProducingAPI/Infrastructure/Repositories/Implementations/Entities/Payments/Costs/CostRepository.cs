using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments.Costs;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Payments.Costs
{
    public class CostRepository(ApplicationDbContext context) : BaseRepository<Cost>(context), ICostRepository
    {
    }
}
