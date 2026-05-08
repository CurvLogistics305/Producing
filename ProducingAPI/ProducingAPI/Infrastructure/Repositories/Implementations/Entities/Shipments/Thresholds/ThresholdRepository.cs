using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Thresholds;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Thresholds;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.Thresholds
{
    public class ThresholdRepository(ApplicationDbContext context) : BaseRepository<Threshold>(context), IThresholdRepository
    {
    }
}
