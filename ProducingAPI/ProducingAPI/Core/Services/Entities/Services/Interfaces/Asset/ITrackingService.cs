using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Tracking;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Asset
{
    public interface ITrackingService
    {
        Task<int> CreateTrackingAsync(CreateTrackingDto trackingDto);
        Task DeleteTrackingAsync(int trackingId);
        Task<List<GetTrackingDto>> GetAllTrackingsAsync();
        Task<GetTrackingDto> GetTrackingByIdAsync(int trackingId);
        Task UpdateTrackingAsync(int trackingId, UpdateTrackingDto trackingDto);
    }
}
