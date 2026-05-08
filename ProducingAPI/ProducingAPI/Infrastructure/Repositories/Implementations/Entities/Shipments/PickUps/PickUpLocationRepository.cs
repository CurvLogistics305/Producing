using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.PickUps;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.PickUps
{
    public class PickUpLocationRepository(ApplicationDbContext context) : BaseRepository<PickUpLocation>(context), IPickUpLocationRepository
    {
    }
}
