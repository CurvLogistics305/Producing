using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments
{
    public interface IShipmentStatusRepository : IBaseRepository<ShipmentStatus>
    {
        // Additional methods specific to ShipmentStatus can be added here
    }
}
