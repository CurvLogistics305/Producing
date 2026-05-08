using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using IntegrationMetadataShipmentDateEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.IntegrationMetadataShipmentDate;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate
{
    public interface IIntegrationMetadataShipmentDateRepository : IBaseRepository<IntegrationMetadataShipmentDateEntity>
    {
        Task<List<int>> GetShipmentDateIdsByIntegrationMetadataId(int integrationMetadataId);
        Task<List<int>> GetIntegrationMetadataIdsByShipmentDateId(int shipmentDateId);
        Task<IntegrationMetadataShipmentDateEntity> GetByIdsAsync(int integrationMetadataId, int shipmentDateId);
        Task DeleteAsync(int integrationMetadataId, int shipmentDateId);
    }
}
