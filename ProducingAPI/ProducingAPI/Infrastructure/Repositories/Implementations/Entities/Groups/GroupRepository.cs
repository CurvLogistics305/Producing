using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.Global.Groups;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Groups;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Groups
{
    public class GroupRepository(ApplicationDbContext context) : BaseRepository<Group>(context), IGroupRepository
    {
        public async Task<Group> GetGroupWithRelationsAsync(int groupId)
        {
            return await _context.Groups
                .Include(g => g.UserGroups)
                    .ThenInclude(ug => ug.User)
                .Include(g => g.UserGroups)
                    .ThenInclude(ug => ug.Permission)
                .Include(g => g.CustomerGroups)
                    .ThenInclude(cg => cg.Customer)
                .FirstOrDefaultAsync(g => g.GroupId == groupId);
        }
    }
}
