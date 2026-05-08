using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Tasks;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Tasks
{
    public class TaskFollowerRepository(ApplicationDbContext context) : BaseRepository<TaskFollower>(context), ITaskFollowerRepository
    {
        public async System.Threading.Tasks.Task CreateTaskFollowerAsync(TaskFollower taskFollower)
        {
            _context.TaskFollowers.Add(taskFollower);
            await _context.SaveChangesAsync();
        }

        public async System.Threading.Tasks.Task DeleteTaskFollowerAsync(int taskId, string followerId)
        {
            var taskFollower = await GetTaskFollowerAsync(taskId, followerId);
            if (taskFollower != null)
            {
                _context.TaskFollowers.Remove(taskFollower);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<TaskFollower>> GetAllTaskFollowersAsync()
        {
            return await _context.TaskFollowers
                .Include(tf => tf.Task)
                .Include(tf => tf.User)
                .ToListAsync();
        }

        public async Task<TaskFollower> GetTaskFollowerAsync(int taskId, string followerId)
        {
            return await _context.TaskFollowers
                .Include(tf => tf.Task)
                .Include(tf => tf.User)
                .FirstOrDefaultAsync(tf => tf.TaskId == taskId && tf.UserId == followerId);
        }

        public async Task<List<TaskFollower>> GetFollowersByTaskIdAsync(int taskId)
        {
            return await _context.TaskFollowers
                .Include(tf => tf.User)
                .Where(tf => tf.TaskId == taskId)
                .ToListAsync();
        }

        public async Task<List<TaskFollower>> GetTasksByFollowerIdAsync(string followerId)
        {
            return await _context.TaskFollowers
                .Include(tf => tf.Task)
                .Where(tf => tf.UserId == followerId)
                .ToListAsync();
        }
    }
}
