using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Deliveries
{
    public class DeliveryLocationRepository(ApplicationDbContext context) : BaseRepository<DeliveryLocation>(context), IDeliveryLocationRepository
    {
    }
}
