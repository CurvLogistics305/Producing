using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Routes;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Routes
{
    public class RoutingSequenceRepository(ApplicationDbContext context) : BaseRepository<RoutingSequence>(context), IRoutingSequenceRepository
    {
    }
}
