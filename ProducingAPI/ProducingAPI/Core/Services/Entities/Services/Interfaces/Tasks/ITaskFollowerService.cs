using ProducingAPI.Core.Domain.DTOs.Entities.Tasks.TaskFollower;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Tasks
{
    public interface ITaskFollowerService
    {
        System.Threading.Tasks.Task CreateTaskFollowerAsync(CreateTaskFollowerDto taskFollowerDto);
        System.Threading.Tasks.Task DeleteTaskFollowerAsync(int taskId, string userId);
        Task<List<GetTaskFollowerDto>> GetAllTaskFollowersAsync();
        Task<List<string>> GetFollowersByTaskIdAsync(int taskId);
        Task<GetTaskFollowerDto> GetTaskFollowerAsync(int taskId, string userId);
        Task<List<int>> GetTasksByFollowerIdAsync(string userId);
    }
}
