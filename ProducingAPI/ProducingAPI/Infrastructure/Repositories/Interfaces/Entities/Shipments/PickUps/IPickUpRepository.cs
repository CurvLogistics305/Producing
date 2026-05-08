using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.PickUps
{
    public interface IPickUpRepository : IBaseRepository<PickUp>
    {
        // Additional methods specific to PickUp can be added here
    }
}
