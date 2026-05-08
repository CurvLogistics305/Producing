using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.LastFreeDay;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface ILastFreeDayService
    {
        Task<int> CreateLastFreeDayAsync(CreateLastFreeDayDto lastFreeDayDto);
        Task DeleteLastFreeDayAsync(int lastFreeDayId);
        Task<List<GetLastFreeDayDto>> GetAllLastFreeDaysAsync();
        Task<GetLastFreeDayDto> GetLastFreeDayByIdAsync(int lastFreeDayId);
        Task UpdateLastFreeDayAsync(int lastFreeDayId, UpdateLastFreeDayDto lastFreeDayDto);
    }
}
