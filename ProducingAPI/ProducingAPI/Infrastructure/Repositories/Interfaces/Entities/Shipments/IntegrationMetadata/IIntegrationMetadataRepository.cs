using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using IntegrationMetadataEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.IntegrationMetadata;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.IntegrationMetadata
{
    public interface IIntegrationMetadataRepository : IBaseRepository<IntegrationMetadataEntity>
    {
    }
}
