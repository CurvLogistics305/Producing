using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Tasks.TaskFollower;
using ProducingAPI.Core.Services.Entities.Interfaces.Tasks;

namespace ProducingAPI.Controllers.Entity.Tasks
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskFollowersController : ControllerBase
    {
        private readonly ITaskFollowerService _taskFollowerService;

        public TaskFollowersController(ITaskFollowerService taskFollowerService)
        {
            _taskFollowerService = taskFollowerService;
        }

        [HttpGet("{taskId}/{userId}")]
        public async Task<IActionResult> GetTaskFollower(int taskId, string userId)
        {
            var taskFollower = await _taskFollowerService.GetTaskFollowerAsync(taskId, userId);

            if (taskFollower == null)
                return NotFound();

            return Ok(taskFollower);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTaskFollowers()
        {
            var taskFollowers = await _taskFollowerService.GetAllTaskFollowersAsync();
            return Ok(taskFollowers);
        }

        [HttpGet("tasks/{followerId}")]
        public async Task<IActionResult> GetTasksByFollowerId(string followerId)
        {
            var taskIds = await _taskFollowerService.GetTasksByFollowerIdAsync(followerId);
            return Ok(taskIds);
        }

        [HttpGet("followers/{taskId}")]
        public async Task<IActionResult> GetFollowersByTaskId(int taskId)
        {
            var followerIds = await _taskFollowerService.GetFollowersByTaskIdAsync(taskId);
            return Ok(followerIds);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTaskFollower([FromBody] CreateTaskFollowerDto taskFollowerDto)
        {
            await _taskFollowerService.CreateTaskFollowerAsync(taskFollowerDto);
            return CreatedAtAction(nameof(GetTaskFollower), new { taskId = taskFollowerDto.TaskId, followerId = taskFollowerDto.UserId }, taskFollowerDto);
        }

        [HttpDelete("{taskId}/{userId}")]
        public async Task<IActionResult> DeleteTaskFollower(int taskId, string userId)
        {
            await _taskFollowerService.DeleteTaskFollowerAsync(taskId, userId);
            return NoContent();
        }
    }
}
