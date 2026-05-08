using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Tasks
{
    public interface ITaskFollowerRepository : IBaseRepository<TaskFollower>
    {
        System.Threading.Tasks.Task CreateTaskFollowerAsync(TaskFollower taskFollower);
        System.Threading.Tasks.Task DeleteTaskFollowerAsync(int taskId, string followerId);
        Task<List<TaskFollower>> GetAllTaskFollowersAsync();
        Task<List<TaskFollower>> GetFollowersByTaskIdAsync(int taskId);
        Task<TaskFollower> GetTaskFollowerAsync(int taskId, string followerId);
        Task<List<TaskFollower>> GetTasksByFollowerIdAsync(string followerId);
    }
}
