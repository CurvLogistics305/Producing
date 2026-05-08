using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.IntegrationMetadata;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using IntegrationMetadataEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.IntegrationMetadata;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Shipments.IntegrationMetadata
{
    public class IntegrationMetadataRepository(ApplicationDbContext context) : BaseRepository<IntegrationMetadataEntity>(context), IIntegrationMetadataRepository
    {
    }
}
