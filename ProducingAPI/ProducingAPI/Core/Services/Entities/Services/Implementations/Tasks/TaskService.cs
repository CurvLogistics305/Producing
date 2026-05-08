using ProducingAPI.Core.Domain.DTOs.Entities.Tasks;
using ProducingAPI.Core.Services.Entities.Interfaces.Tasks;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Tasks;
using TaskEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks.Task;

namespace ProducingAPI.Core.Services.Entities.Implementations.Tasks
{
    public class TaskService(ITaskRepository taskRepository,
            IUserService userService) : ITaskService
    {
        private readonly ITaskRepository _taskRepository = taskRepository;
        private readonly IUserService _userService = userService;

        public async Task<GetTaskDto> GetTaskByIdAsync(int taskId)
        {
            var task = await _taskRepository.GetByIdAsync(taskId) ??
                throw new Exception("Task not found");

            return new GetTaskDto
            {
                TaskId = task.TaskId,
                Name = task.Name,
                Description = task.Description,
                Completed = task.Completed,
                Overdue = task.Overdue,
                DueDate = task.DueDate,
                CreatedById = task.CreatedBy.UserId,
                AssigneeId = task.Assignee?.UserId
                //NOTE: Followers i gjen me TaskId te TaskFollowersController prej Angular masi tbojsh GET ktu me marr TaskId
                //Followers = task.Followers.Select(f => new TaskFollowerDto { /* map follower */ }).ToList(),
                //NOTE: PRITJE
                //Links = task.Links.Select(l => new LinkDto { /* map link */ }).ToList(),
                //Reminders = task.Reminders.Select(r => new ReminderDto { /* map reminder */ }).ToList()
            };
        }

        public async Task<List<GetTaskDto>> GetAllTasksAsync()
        {
            var tasks = await _taskRepository.GetAllAsync();
            return [.. tasks.Select(t => new GetTaskDto
            {
                TaskId = t.TaskId,
                Name = t.Name,
                Description = t.Description,
                Completed = t.Completed,
                Overdue = t.Overdue,
                DueDate = t.DueDate,
                CreatedById = t.CreatedBy.UserId,
                AssigneeId = t.Assignee?.UserId
                //Followers = t.Followers.Select(f => new TaskFollowerDto { /* map follower */ }).ToList(),
                //Links = t.Links.Select(l => new LinkDto { /* map link */ }).ToList(),
                //Reminders = t.Reminders.Select(r => new ReminderDto { /* map reminder */ }).ToList()
            })];
        }

        public async Task<int> CreateTaskAsync(CreateTaskDto taskDto)
        {
            _ = await _userService.GetUserByIdAsync(taskDto.CreatedById) ??
                throw new Exception("Author not found");

            _ = await _userService.GetUserByIdAsync(taskDto.AssigneeId) ??
                throw new Exception("Assignee not found");

            var task = new TaskEntity
            {
                Name = taskDto.Name,
                Description = taskDto.Description,
                Completed = taskDto.Completed,
                Overdue = taskDto.Overdue,
                DueDate = taskDto.DueDate,
                CreatedById = taskDto.CreatedById,
                AssigneeId = taskDto.AssigneeId
            };

            await _taskRepository.AddAsync(task);

            return task.TaskId;
        }

        public async Task UpdateTaskAsync(int taskId, UpdateTaskDto taskDto)
        {
            var task = await _taskRepository.GetByIdAsync(taskId) ??
                throw new Exception("Task not found");

            task.Name = taskDto.Name;
            task.Description = taskDto.Description;
            task.Completed = taskDto.Completed;
            task.Overdue = taskDto.Overdue;
            task.DueDate = taskDto.DueDate;

            if (taskDto.AssigneeId != null)
            {
                _ = await _userService.GetUserByIdAsync(taskDto.AssigneeId) ??
                    throw new Exception("Assignee not found");

                task.AssigneeId = taskDto.AssigneeId;
            }

            await _taskRepository.UpdateAsync(task);
        }

        public async Task DeleteTaskAsync(int taskId)
        {
            await _taskRepository.DeleteAsync(taskId);
        }
    }
}
