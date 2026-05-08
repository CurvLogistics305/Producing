using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Thresholds;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Thresholds
{
    public interface IThresholdService
    {
        Task<int> CreateThresholdAsync(CreateThresholdDto thresholdDto);
        Task DeleteThresholdAsync(int thresholdId);
        Task<List<GetThresholdDto>> GetAllThresholdsAsync();
        Task<GetThresholdDto> GetThresholdByIdAsync(int thresholdId);
        Task UpdateThresholdAsync(int thresholdId, UpdateThresholdDto thresholdDto);
    }
}
