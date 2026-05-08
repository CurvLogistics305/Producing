using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Locations;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Locations
{
    public class LocationInfoRepository(ApplicationDbContext context) : BaseRepository<LocationInfo>(context), ILocationInfoRepository
    {
    }
}
