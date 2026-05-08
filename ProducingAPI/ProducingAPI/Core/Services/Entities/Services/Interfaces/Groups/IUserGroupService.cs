using ProducingAPI.Core.Domain.DTOs.Entities.Groups.UserGroup;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Groups
{
    public interface IUserGroupService
    {
        Task<List<GetUserGroupDto>> GetAllUserGroupsAsync();
        Task<GetUserGroupDto> GetUserGroupAsync(string userId, int groupId);
        Task<List<GetUserGroupDto>> GetUserGroupsByGroupIdAsync(int groupId);
        Task<List<GetUserGroupDto>> GetUserGroupsByUserIdAsync(string userId);
        Task UpdateUserGroupAsync(string userId, int groupId, UpdateUserGroupDto userGroupDto);
        Task<GetUserGroupDto> CreateUserGroupAsync(CreateUserGroupDto userGroupDto);
        Task DeleteUserGroupAsync(string userId, int groupId);
    }
}
