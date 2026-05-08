using ProducingAPI.Core.Domain.DTOs.Entities.Tasks.TaskFollower;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks;
using ProducingAPI.Core.Services.Entities.Interfaces.Tasks;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Tasks;

namespace ProducingAPI.Core.Services.Entities.Implementations.Tasks
{
    public class TaskFollowerService(ITaskFollowerRepository taskFollowerRepository,
            IUserService userService,
            ITaskService taskService) : ITaskFollowerService
    {
        private readonly ITaskFollowerRepository _taskFollowerRepository = taskFollowerRepository;
        private readonly IUserService _userService = userService;
        private readonly ITaskService _taskService = taskService;

        public async Task<GetTaskFollowerDto> GetTaskFollowerAsync(int taskId, string userId)
        {
            var taskFollower = await _taskFollowerRepository.GetTaskFollowerAsync(taskId, userId) ??
                throw new Exception("TaskFollower not found");

            return new GetTaskFollowerDto
            {
                TaskId = taskFollower.TaskId,
                UserId = taskFollower.UserId
            };
        }

        public async Task<List<GetTaskFollowerDto>> GetAllTaskFollowersAsync()
        {
            var taskFollowers = await _taskFollowerRepository.GetAllTaskFollowersAsync();
            return taskFollowers.Select(tf => new GetTaskFollowerDto
            {
                TaskId = tf.TaskId,
                UserId = tf.UserId
            }).ToList();
        }

        public async Task<List<int>> GetTasksByFollowerIdAsync(string userId)
        {
            var taskFollowers = await _taskFollowerRepository.GetTasksByFollowerIdAsync(userId);
            return taskFollowers.Select(tf => tf.TaskId).ToList();
        }

        public async Task<List<string>> GetFollowersByTaskIdAsync(int taskId)
        {
            var taskFollowers = await _taskFollowerRepository.GetFollowersByTaskIdAsync(taskId);
            return taskFollowers.Select(tf => tf.UserId).ToList();
        }

        public async System.Threading.Tasks.Task CreateTaskFollowerAsync(CreateTaskFollowerDto taskFollowerDto)
        {
            var user = await _userService.GetUserByIdAsync(taskFollowerDto.UserId);
            var task = await _taskService.GetTaskByIdAsync(taskFollowerDto.TaskId);

            if (task == null || user == null)
                throw new Exception("Task or User not found");

            var taskFollower = new TaskFollower
            {
                TaskId = taskFollowerDto.TaskId,
                UserId = taskFollowerDto.UserId
            };

            await _taskFollowerRepository.CreateTaskFollowerAsync(taskFollower);
        }

        public async System.Threading.Tasks.Task DeleteTaskFollowerAsync(int taskId, string userId)
        {
            await _taskFollowerRepository.DeleteTaskFollowerAsync(taskId, userId);
        }
    }
}
