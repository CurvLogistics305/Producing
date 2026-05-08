using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Thresholds;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Thresholds
{
    public interface ILateThresholdRepository : IBaseRepository<LateThreshold>
    {
    }
}
