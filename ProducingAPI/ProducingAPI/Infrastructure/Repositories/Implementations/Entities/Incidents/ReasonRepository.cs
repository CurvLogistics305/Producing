using ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Incidents;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Incidents
{
    public class ReasonRepository(ApplicationDbContext context) : BaseRepository<Reason>(context), IReasonRepository
    {
    }
}
