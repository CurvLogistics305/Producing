using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata.IntegrationMetadataShipmentDate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.IntegrationMetadata;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class IntegrationMetadataService(IIntegrationMetadataRepository integrationMetadataRepository) : IIntegrationMetadataService
    {
        private readonly IIntegrationMetadataRepository _integrationMetadataRepository = integrationMetadataRepository;

        public async Task<GetIntegrationMetadataDto> GetIntegrationMetadataByIdAsync(int integrationMetadataId)
        {
            var integrationMetadata = await _integrationMetadataRepository.GetByIdAsync(integrationMetadataId);

            return integrationMetadata == null
                ? throw new Exception("IntegrationMetadata not found")
                : new GetIntegrationMetadataDto
                {
                    IntegrationMetadataId = integrationMetadata.IntegrationMetadataId,
                    Type = integrationMetadata.Type,
                    CurrentLocation = integrationMetadata.CurrentLocation,
                    Status = integrationMetadata.Status,
                    YardLocation = integrationMetadata.YardLocation,
                    ContainerTerminal = integrationMetadata.ContainerTerminal,
                    DestinationId = integrationMetadata.DestinationId.Value,
                    IntegrationMetadataShipmentDates = [.. integrationMetadata.IntegrationMetadataShipmentDates
                        .Select(imd => new GetIntegrationMetadataShipmentDateDto
                        {
                            IntegrationMetadataId = imd.IntegrationMetadataId,
                            ShipmentDateId = imd.ShipmentDateId
                        })]
                };
        }

        public async Task<List<GetIntegrationMetadataDto>> GetAllIntegrationMetadatasAsync()
        {
            var integrationMetadatas = await _integrationMetadataRepository.GetAllAsync();

            return [.. integrationMetadatas.Select(im => new GetIntegrationMetadataDto
            {
                IntegrationMetadataId = im.IntegrationMetadataId,
                Type = im.Type,
                CurrentLocation = im.CurrentLocation,
                Status = im.Status,
                YardLocation = im.YardLocation,
                ContainerTerminal = im.ContainerTerminal,
                DestinationId = im.DestinationId.Value,
                IntegrationMetadataShipmentDates = [.. im.IntegrationMetadataShipmentDates
                    .Select(imd => new GetIntegrationMetadataShipmentDateDto
                    {
                        IntegrationMetadataId = imd.IntegrationMetadataId,
                        ShipmentDateId = imd.ShipmentDateId
                    })]
            })];
        }

        public async Task<int> CreateIntegrationMetadataAsync(CreateIntegrationMetadataDto integrationMetadataDto)
        {
            var integrationMetadata = new IntegrationMetadata
            {
                Type = integrationMetadataDto.Type,
                CurrentLocation = integrationMetadataDto.CurrentLocation,
                Status = integrationMetadataDto.Status,
                YardLocation = integrationMetadataDto.YardLocation,
                ContainerTerminal = integrationMetadataDto.ContainerTerminal,
                DestinationId = integrationMetadataDto.DestinationId,
                IntegrationMetadataShipmentDates = [.. integrationMetadataDto.ShipmentDateIds.Select(id => new IntegrationMetadataShipmentDate
                {
                    ShipmentDateId = id
                })]
            };

            await _integrationMetadataRepository.AddAsync(integrationMetadata);

            return integrationMetadata.IntegrationMetadataId;
        }

        public async Task UpdateIntegrationMetadataAsync(int integrationMetadataId, UpdateIntegrationMetadataDto integrationMetadataDto)
        {
            var integrationMetadata = await _integrationMetadataRepository.GetByIdAsync(integrationMetadataId) ??
                throw new Exception("IntegrationMetadata not found");

            integrationMetadata.Type = integrationMetadataDto.Type;
            integrationMetadata.CurrentLocation = integrationMetadataDto.CurrentLocation;
            integrationMetadata.Status = integrationMetadataDto.Status;
            integrationMetadata.YardLocation = integrationMetadataDto.YardLocation;
            integrationMetadata.ContainerTerminal = integrationMetadataDto.ContainerTerminal;
            integrationMetadata.DestinationId = integrationMetadataDto.DestinationId;

            // Update the shipment dates
            integrationMetadata.IntegrationMetadataShipmentDates.Clear();
            integrationMetadata.IntegrationMetadataShipmentDates = [.. integrationMetadataDto.ShipmentDateIds.Select(id => new IntegrationMetadataShipmentDate
            {
                ShipmentDateId = id
            })];

            await _integrationMetadataRepository.UpdateAsync(integrationMetadata);
        }

        public async Task DeleteIntegrationMetadataAsync(int integrationMetadataId)
        {
            await _integrationMetadataRepository.DeleteAsync(integrationMetadataId);
        }
    }
}
