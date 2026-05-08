using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Times.LayoverTime;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Times
{
    public interface ILayoverTimeService
    {
        Task<int> CreateLayoverTimeAsync(CreateLayoverTimeDto layoverTimeDto);
        Task DeleteLayoverTimeAsync(int layoverTimeId);
        Task<List<GetLayoverTimeDto>> GetAllLayoverTimesAsync();
        Task<GetLayoverTimeDto> GetLayoverTimeByIdAsync(int layoverTimeId);
        Task UpdateLayoverTimeAsync(int layoverTimeId, UpdateLayoverTimeDto layoverTimeDto);
    }
}
