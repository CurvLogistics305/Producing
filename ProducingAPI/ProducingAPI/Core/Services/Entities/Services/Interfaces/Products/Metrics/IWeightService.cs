using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Weight;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics
{
    public interface IWeightService
    {
        Task<int> CreateWeightAsync(CreateWeightDto weightDto);
        Task DeleteWeightAsync(int weightId);
        Task<List<GetWeightDto>> GetAllWeightsAsync();
        Task<GetWeightDto> GetWeightByIdAsync(int weightId);
        Task UpdateWeightAsync(int weightId, UpdateWeightDto weightDto);
    }
}
