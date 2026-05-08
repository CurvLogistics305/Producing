using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.IntegrationMetadata;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IIntegrationMetadataService
    {
        Task<int> CreateIntegrationMetadataAsync(CreateIntegrationMetadataDto integrationMetadataDto);
        Task DeleteIntegrationMetadataAsync(int integrationMetadataId);
        Task<List<GetIntegrationMetadataDto>> GetAllIntegrationMetadatasAsync();
        Task<GetIntegrationMetadataDto> GetIntegrationMetadataByIdAsync(int integrationMetadataId);
        Task UpdateIntegrationMetadataAsync(int integrationMetadataId, UpdateIntegrationMetadataDto integrationMetadataDto);
    }
}
