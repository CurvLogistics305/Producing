using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class IntegrationMetadataShipmentDateService(IIntegrationMetadataShipmentDateRepository integrationMetadataShipmentDateRepository) : IIntegrationMetadataShipmentDateService
    {
        private readonly IIntegrationMetadataShipmentDateRepository _integrationMetadataShipmentDateRepository = integrationMetadataShipmentDateRepository;

        public async Task<List<GetIntegrationMetadataShipmentDateDto>> GetAllIntegrationMetadaShipmentDatesAsync()
        {
            var entries = await _integrationMetadataShipmentDateRepository.GetAllAsync();
            return [.. entries.Select(entry => new GetIntegrationMetadataShipmentDateDto
            {
                IntegrationMetadataId = entry.IntegrationMetadataId,
                ShipmentDateId = entry.ShipmentDateId
            })];
        }

        public async Task<GetIntegrationMetadataShipmentDateDto> GetIntegrationMetadaShipmentDateByIdsAsync(int integrationMetadataId, int shipmentDateId)
        {
            var integrationMetadataShipmentDate = await _integrationMetadataShipmentDateRepository.GetByIdsAsync(integrationMetadataId, shipmentDateId);

            return integrationMetadataShipmentDate == null ? null : new GetIntegrationMetadataShipmentDateDto
            {
                IntegrationMetadataId = integrationMetadataShipmentDate.IntegrationMetadataId,
                ShipmentDateId = integrationMetadataShipmentDate.ShipmentDateId
            };
        }

        public async Task<(int IntegrationMetadataId, int ShipmentDateId)> CreateIntegrationMetadataShipmentDateAsync(CreateIntegrationMetadataShipmentDateDto integrationMetadataShipmentDateDto)
        {
            var integrationMetadataShipmentDate = new IntegrationMetadataShipmentDate
            {
                IntegrationMetadataId = integrationMetadataShipmentDateDto.IntegrationMetadataId,
                ShipmentDateId = integrationMetadataShipmentDateDto.ShipmentDateId
            };

            await _integrationMetadataShipmentDateRepository.AddAsync(integrationMetadataShipmentDate);

            return (integrationMetadataShipmentDate.IntegrationMetadataId, integrationMetadataShipmentDate.ShipmentDateId);
        }

        public async Task DeleteIntegrationMetadataShipmentDateAsync(int integrationMetadataId, int shipmentDateId)
        {
            await _integrationMetadataShipmentDateRepository.DeleteAsync(integrationMetadataId, shipmentDateId);
        }

        public async Task<List<int>> GetShipmentDateIdsByIntegrationMetadataIdAsync(int integrationMetadataId)
        {
            return await _integrationMetadataShipmentDateRepository.GetShipmentDateIdsByIntegrationMetadataId(integrationMetadataId);
        }

        public async Task<List<int>> GetIntegrationMetadataIdsByShipmentDateIdAsync(int shipmentDateId)
        {
            return await _integrationMetadataShipmentDateRepository.GetIntegrationMetadataIdsByShipmentDateId(shipmentDateId);
        }
    }
}
