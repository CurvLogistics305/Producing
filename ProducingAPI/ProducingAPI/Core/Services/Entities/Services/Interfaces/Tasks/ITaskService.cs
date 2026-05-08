using ProducingAPI.Core.Domain.DTOs.Entities.Tasks;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Tasks
{
    public interface ITaskService
    {
        Task<int> CreateTaskAsync(CreateTaskDto taskDto);
        Task DeleteTaskAsync(int taskId);
        Task<List<GetTaskDto>> GetAllTasksAsync();
        Task<GetTaskDto> GetTaskByIdAsync(int taskId);
        Task UpdateTaskAsync(int taskId, UpdateTaskDto taskDto);
    }
}
