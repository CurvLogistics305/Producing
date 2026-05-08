using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IIntegrationMetadataShipmentDateService
    {
        Task<(int IntegrationMetadataId, int ShipmentDateId)> CreateIntegrationMetadataShipmentDateAsync(CreateIntegrationMetadataShipmentDateDto integrationMetadataShipmentDateDto);
        Task DeleteIntegrationMetadataShipmentDateAsync(int integrationMetadataId, int shipmentDateId);
        Task<List<GetIntegrationMetadataShipmentDateDto>> GetAllIntegrationMetadaShipmentDatesAsync();
        Task<GetIntegrationMetadataShipmentDateDto> GetIntegrationMetadaShipmentDateByIdsAsync(int integrationMetadataId, int shipmentDateId);
        Task<List<int>> GetIntegrationMetadataIdsByShipmentDateIdAsync(int shipmentDateId);
        Task<List<int>> GetShipmentDateIdsByIntegrationMetadataIdAsync(int integrationMetadataId);
    }
}
