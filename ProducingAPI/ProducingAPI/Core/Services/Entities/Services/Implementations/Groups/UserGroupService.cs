using ProducingAPI.Core.Domain.DTOs.Entities.Groups.UserGroup;
using ProducingAPI.Core.Domain.Entities.Global.Groups;
using ProducingAPI.Core.Services.Entities.Interfaces.Groups;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Groups;

namespace ProducingAPI.Core.Services.Entities.Implementations.Groups
{
    public class UserGroupService(
            IUserGroupRepository userGroupRepository,
            IUserService userService,
            IGroupService groupService,
            IPermissionService permissionService) : IUserGroupService
    {
        private readonly IUserGroupRepository _userGroupRepository = userGroupRepository;
        private readonly IUserService _userService = userService;
        private readonly IGroupService _groupService = groupService;
        private readonly IPermissionService _permissionService = permissionService;

        public async Task<GetUserGroupDto> GetUserGroupAsync(string userId, int groupId)
        {
            var userGroup = await _userGroupRepository.GetUserGroupAsync(userId, groupId)
                ?? throw new Exception("UserGroup not found");

            return new GetUserGroupDto
            {
                UserId = userGroup.UserId,
                GroupId = userGroup.GroupId,
                PermissionId = userGroup.PermissionId,
                UserName = $"{userGroup.User?.FirstName} {userGroup.User?.LastName}", // Assuming User entity has a Name property
                GroupName = userGroup.Group?.Name, // Assuming Group entity has a Name property
                PermissionName = userGroup.Permission?.Name // Assuming Permission entity has a Name property
            };
        }

        public async Task<List<GetUserGroupDto>> GetAllUserGroupsAsync()
        {
            var userGroups = await _userGroupRepository.GetAllUserGroupsAsync();

            return userGroups.Select(ug => new GetUserGroupDto
            {
                UserId = ug.UserId,
                GroupId = ug.GroupId,
                PermissionId = ug.PermissionId,
                UserName = $"{ug.User?.FirstName} {ug.User?.LastName}",
                GroupName = ug.Group?.Name,
                PermissionName = ug.Permission?.Name
            }).ToList();
        }

        public async Task<GetUserGroupDto> CreateUserGroupAsync(CreateUserGroupDto userGroupDto)
        {
            var user = await _userService.GetUserByIdAsync(userGroupDto.UserId) ?? throw new Exception("User not found");

            var group = await _groupService.GetGroupByIdAsync(userGroupDto.GroupId) ?? throw new Exception("Group not found");

            var permission = await _permissionService.GetPermissionByIdAsync(userGroupDto.PermissionId) ?? throw new Exception("Permission not found");

            var userGroup = new UserGroup
            {
                UserId = userGroupDto.UserId,
                GroupId = userGroupDto.GroupId,
                PermissionId = userGroupDto.PermissionId
            };

            await _userGroupRepository.AddAsync(userGroup);

            return new GetUserGroupDto
            {
                UserId = userGroup.UserId,
                GroupId = userGroup.GroupId,
                PermissionId = userGroup.PermissionId,
                UserName = $"{user.FirstName} {user.LastName}",
                GroupName = group.Name,
                PermissionName = permission.Name
            };
        }

        public async Task UpdateUserGroupAsync(string userId, int groupId, UpdateUserGroupDto userGroupDto)
        {
            var userGroup = await _userGroupRepository.GetUserGroupAsync(userId, groupId)
                ?? throw new Exception("UserGroup not found");

            _ = await _permissionService.GetPermissionByIdAsync(userGroupDto.PermissionId) ??
                throw new Exception("Permission not found");

            userGroup.PermissionId = userGroupDto.PermissionId;

            await _userGroupRepository.UpdateAsync(userGroup);
        }

        public async Task DeleteUserGroupAsync(string userId, int groupId)
        {
            _ = await _userGroupRepository.GetUserGroupAsync(userId, groupId) ?? throw new Exception("UserGroup not found");

            await _userGroupRepository.DeleteUserGroupAsync(userId, groupId);
        }

        public async Task<List<GetUserGroupDto>> GetUserGroupsByUserIdAsync(string userId)
        {
            var userGroups = await _userGroupRepository.GetUserGroupsByUserIdAsync(userId);

            return userGroups.Select(ug => new GetUserGroupDto
            {
                UserId = ug.UserId,
                GroupId = ug.GroupId,
                PermissionId = ug.PermissionId,
                UserName = $"{ug.User?.FirstName} {ug.User?.LastName}",
                GroupName = ug.Group?.Name,
                PermissionName = ug.Permission?.Name
            }).ToList();
        }

        public async Task<List<GetUserGroupDto>> GetUserGroupsByGroupIdAsync(int groupId)
        {
            var userGroups = await _userGroupRepository.GetUserGroupsByGroupIdAsync(groupId);

            return userGroups.Select(ug => new GetUserGroupDto
            {
                UserId = ug.UserId,
                GroupId = ug.GroupId,
                PermissionId = ug.PermissionId,
                UserName = $"{ug.User?.FirstName} {ug.User?.LastName}",
                GroupName = ug.Group?.Name,
                PermissionName = ug.Permission?.Name
            }).ToList();
        }
    }
}
