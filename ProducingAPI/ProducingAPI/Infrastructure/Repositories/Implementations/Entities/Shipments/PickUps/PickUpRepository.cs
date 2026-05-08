using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.PickUps;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Shipments.PickUps
{
    public class PickUpRepository(ApplicationDbContext context) : BaseRepository<PickUp>(context), IPickUpRepository
    {
    }
}
