using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Tasks
{
    public interface ITaskRepository : IBaseRepository<Core.Domain.Entities.BusinessEntity.Tasks.Task>
    {
    }
}
