using ProducingAPI.Core.Domain.Entities.Global.Groups;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Groups
{
    public interface IUserGroupRepository : IBaseRepository<UserGroup>
    {
        Task<List<UserGroup>> GetAllUserGroupsAsync();
        Task<UserGroup> GetUserGroupAsync(string userId, int groupId);
        Task<List<UserGroup>> GetUserGroupsByGroupIdAsync(int groupId);
        Task<List<UserGroup>> GetUserGroupsByUserIdAsync(string userId);
        Task DeleteUserGroupAsync(string userId, int groupId);
    }
}
