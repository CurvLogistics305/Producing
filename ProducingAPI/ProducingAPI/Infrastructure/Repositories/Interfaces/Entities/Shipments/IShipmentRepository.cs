using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments
{
    public interface IShipmentRepository : IBaseRepository<Shipment>
    {
        // Additional methods specific to Shipment can be added here
    }
}
