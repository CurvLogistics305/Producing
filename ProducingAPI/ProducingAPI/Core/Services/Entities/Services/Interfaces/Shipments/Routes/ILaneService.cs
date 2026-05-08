using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.Lane;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface ILaneService
    {
        Task<int> CreateLaneAsync(CreateLaneDto laneDto);
        Task DeleteLaneAsync(int laneId);
        Task<List<GetLaneDto>> GetAllLanesAsync();
        Task<GetLaneDto> GetLaneByIdAsync(int laneId);
        Task UpdateLaneAsync(int laneId, UpdateLaneDto laneDto);
    }
}
