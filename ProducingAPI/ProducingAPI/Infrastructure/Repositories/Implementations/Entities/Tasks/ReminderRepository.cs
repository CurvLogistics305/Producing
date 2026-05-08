using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Tasks;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Tasks
{
    public class ReminderRepository(ApplicationDbContext context) : BaseRepository<Reminder>(context), IReminderRepository
    {
    }
}
