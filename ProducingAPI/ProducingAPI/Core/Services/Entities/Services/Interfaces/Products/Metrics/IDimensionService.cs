using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Dimension;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics
{
    public interface IDimensionService
    {
        Task<int> CreateDimensionAsync(CreateDimensionDto dimensionDto);
        Task DeleteDimensionAsync(int dimensionId);
        Task<List<GetDimensionDto>> GetAllDimensionsAsync();
        Task<GetDimensionDto> GetDimensionByIdAsync(int dimensionId);
        Task UpdateDimensionAsync(int dimensionId, UpdateDimensionDto dimensionDto);
    }
}
