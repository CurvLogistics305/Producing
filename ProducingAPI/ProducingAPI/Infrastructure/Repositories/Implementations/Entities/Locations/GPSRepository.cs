using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Locations;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Locations
{
    public class GPSRepository(ApplicationDbContext context) : BaseRepository<Gps>(context), IGPSRepository
    {
    }
}
