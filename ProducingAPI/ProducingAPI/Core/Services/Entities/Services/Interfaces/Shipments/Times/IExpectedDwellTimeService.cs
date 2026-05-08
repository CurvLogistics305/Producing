using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Times.ExpectedDwellTime;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Times
{
    public interface IExpectedDwellTimeService
    {
        Task<int> CreateExpectedDwellTimeAsync(CreateExpectedDwellTimeDto expectedDwellTimeDto);
        Task DeleteExpectedDwellTimeAsync(int expectedDwellTimeId);
        Task<List<GetExpectedDwellTimeDto>> GetAllExpectedDwellTimesAsync();
        Task<GetExpectedDwellTimeDto> GetExpectedDwellTimeByIdAsync(int expectedDwellTimeId);
        Task UpdateExpectedDwellTimeAsync(int expectedDwellTimeId, UpdateExpectedDwellTimeDto expectedDwellTimeDto);
    }
}
