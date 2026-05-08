using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.Global.Groups;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Groups;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Groups
{
    public class UserGroupRepository(ApplicationDbContext context) : BaseRepository<UserGroup>(context), IUserGroupRepository
    {
        public async Task<UserGroup> GetUserGroupAsync(string userId, int groupId)
        {
            return await _context.UserGroups
                .Include(ug => ug.User)        // Include related User
                .Include(ug => ug.Group)       // Include related Group
                .Include(ug => ug.Permission)  // Include related Permission
                .FirstOrDefaultAsync(ug => ug.UserId == userId && ug.GroupId == groupId);
        }

        public async Task<List<UserGroup>> GetAllUserGroupsAsync()
        {
            return await _context.UserGroups
                .Include(ug => ug.User)
                .Include(ug => ug.Group)
                .Include(ug => ug.Permission)
                .ToListAsync();
        }

        public async Task<List<UserGroup>> GetUserGroupsByUserIdAsync(string userId)
        {
            return await _context.UserGroups
                .Where(ug => ug.UserId == userId)
                .Include(ug => ug.Group)
                .Include(ug => ug.Permission)
                .ToListAsync();
        }

        public async Task<List<UserGroup>> GetUserGroupsByGroupIdAsync(int groupId)
        {
            return await _context.UserGroups
                .Where(ug => ug.GroupId == groupId)
                .Include(ug => ug.User)
                .Include(ug => ug.Permission)
                .ToListAsync();
        }

        public async Task DeleteUserGroupAsync(string userId, int groupId)
        {
            var userGroup = await _context.UserGroups
                .FirstOrDefaultAsync(ug => ug.UserId == userId && ug.GroupId == groupId);

            if (userGroup != null)
            {
                _context.UserGroups.Remove(userGroup);
                await _context.SaveChangesAsync();
            }
            else
                throw new Exception("UserGroup not found");
        }
    }
}
