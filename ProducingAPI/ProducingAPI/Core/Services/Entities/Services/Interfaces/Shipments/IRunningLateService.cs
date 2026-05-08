using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.RunningLate;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IRunningLateService
    {
        Task<int> CreateRunningLateAsync(CreateRunningLateDto runningLateDto);
        Task DeleteRunningLateAsync(int runningLateId);
        Task<List<GetRunningLateDto>> GetAllRunningLatesAsync();
        Task<GetRunningLateDto> GetRunningLateByIdAsync(int runningLateId);
        Task UpdateRunningLateAsync(int runningLateId, UpdateRunningLateDto runningLateDto);
    }
}
