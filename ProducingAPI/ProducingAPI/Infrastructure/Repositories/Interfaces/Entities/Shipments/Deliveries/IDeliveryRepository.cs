using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Deliveries
{
    public interface IDeliveryRepository : IBaseRepository<Delivery>
    {
        // Additional methods specific to Delivery can be added here
    }
}
