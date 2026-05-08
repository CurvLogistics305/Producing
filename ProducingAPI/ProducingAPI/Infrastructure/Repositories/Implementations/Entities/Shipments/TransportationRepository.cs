using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Shipments
{
    public class TransportationRepository(ApplicationDbContext context) : BaseRepository<Transportation>(context), ITransportationRepository
    {
    }
}
