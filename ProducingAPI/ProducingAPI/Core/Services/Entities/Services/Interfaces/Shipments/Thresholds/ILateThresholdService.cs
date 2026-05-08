using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Thresholds.LateThreshold;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Thresholds
{
    public interface ILateThresholdService
    {
        Task<int> CreateLateThresholdAsync(CreateLateThresholdDto lateThresholdDto);
        Task DeleteLateThresholdAsync(int lateThresholdId);
        Task<List<GetLateThresholdDto>> GetAllLateThresholdsAsync();
        Task<GetLateThresholdDto> GetLateThresholdByIdAsync(int lateThresholdId);
        Task UpdateLateThresholdAsync(int lateThresholdId, UpdateLateThresholdDto lateThresholdDto);
    }
}
