using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Times;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Times;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Times
{
    public class ExpectedDwellTimeRepository(ApplicationDbContext context) : BaseRepository<ExpectedDwellTime>(context), IExpectedDwellTimeRepository
    {
    }
}
