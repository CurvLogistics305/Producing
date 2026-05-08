using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Tasks;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Tasks
{
    public class TaskRepository(ApplicationDbContext context) : BaseRepository<Core.Domain.Entities.BusinessEntity.Tasks.Task>(context), ITaskRepository
    {
    }
}
