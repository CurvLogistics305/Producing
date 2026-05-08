using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.FragmentDistance;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface IFragmentDistanceService
    {
        Task<int> CreateFragmentDistanceAsync(CreateFragmentDistanceDto fragmentDistanceDto);
        Task DeleteFragmentDistanceAsync(int fragmentDistanceId);
        Task<List<GetFragmentDistanceDto>> GetAllFragmentDistancesAsync();
        Task<GetFragmentDistanceDto> GetFragmentDistanceByIdAsync(int fragmentDistanceId);
        Task UpdateFragmentDistanceAsync(int fragmentDistanceId, UpdateFragmentDistanceDto fragmentDistanceDto);
    }
}