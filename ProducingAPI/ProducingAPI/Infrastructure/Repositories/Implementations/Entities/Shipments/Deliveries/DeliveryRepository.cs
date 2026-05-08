using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Shipments.Deliveries
{
    public class DeliveryRepository(ApplicationDbContext context) : BaseRepository<Delivery>(context), IDeliveryRepository
    {
    }
}
