using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Asset;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Assets
{
    public class TrackingRepository(ApplicationDbContext context) : BaseRepository<Tracking>(context), ITrackingRepository
    {
    }
}
