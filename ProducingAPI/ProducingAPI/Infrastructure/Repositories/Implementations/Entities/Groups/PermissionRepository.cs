using ProducingAPI.Core.Domain.Entities.Global.Groups;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Groups;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Groups
{
    public class PermissionRepository(ApplicationDbContext context) : BaseRepository<Permission>(context), IPermissionRepository
    {
    }
}
