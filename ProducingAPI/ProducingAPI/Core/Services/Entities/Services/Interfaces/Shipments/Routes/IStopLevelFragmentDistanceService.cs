using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.StopLevelFragmentDistance;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface IStopLevelFragmentDistanceService
    {
        Task<int> CreateStopLevelFragmentDistanceAsync(CreateStopLevelFragmentDistanceDto stopLevelFragmentDistanceDto);
        Task DeleteStopLevelFragmentDistanceAsync(int stopLevelFragmentDistanceId);
        Task<List<GetStopLevelFragmentDistanceDto>> GetAllStopLevelFragmentDistancesAsync();
        Task<GetStopLevelFragmentDistanceDto> GetStopLevelFragmentDistanceByIdAsync(int stopLevelFragmentDistanceId);
        Task UpdateStopLevelFragmentDistanceAsync(int stopLevelFragmentDistanceId, UpdateStopLevelFragmentDistanceDto stopLevelFragmentDistanceDto);
    }
}
