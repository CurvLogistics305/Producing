using ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Incidents;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Incidents
{
    public class IncidentRepository(ApplicationDbContext context) : BaseRepository<Incident>(context), IIncidentRepository
    {
    }
}
