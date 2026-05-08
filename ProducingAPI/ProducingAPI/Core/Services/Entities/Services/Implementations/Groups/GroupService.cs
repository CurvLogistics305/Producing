using ProducingAPI.Core.Domain.DTOs.Entities.Groups;
using ProducingAPI.Core.Domain.Entities.Global.Groups;
using ProducingAPI.Core.Services.Entities.Interfaces.Groups;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Groups;

namespace ProducingAPI.Core.Services.Entities.Implementations.Groups
{
    //NOTE: ka mundsi qe duhet me injektu servise per UserGroup edhe CustomerGroup
    public class GroupService(IGroupRepository groupRepository) : IGroupService
    {
        private readonly IGroupRepository _groupRepository = groupRepository;

        public async Task<GetGroupDto> GetGroupByIdAsync(int groupId)
        {
            //var group = await _groupRepository.GetGroupWithRelationsAsync(groupId)
            //           ?? throw new Exception("Group not found");
            var group = await _groupRepository.GetByIdAsync(groupId)
                        ?? throw new Exception("Group not found");

            return new GetGroupDto
            {
                GroupId = group.GroupId,
                Name = group.Name,
                Description = group.Description,
                Deleted = group.Deleted,
                //UserGroups = group.UserGroups.Select(ug => new GetUserGroupDto
                //{
                //    UserId = ug.UserId,
                //    GroupId = ug.GroupId,
                //    PermissionId = ug.PermissionId
                //}).ToList(),
                //CustomerGroups = group.CustomerGroups.Select(cg => new GetCustomerGroupDto
                //{
                //    CustomerId = cg.CustomerId,
                //    GroupId = cg.GroupId,
                //    AssignedOn = cg.AssignedOn,
                //    Role = cg.Role,
                //    Status = cg.Status
                //}).ToList()
            };
        }

        public async Task<List<GetGroupDto>> GetAllGroupsAsync()
        {
            var groups = await _groupRepository.GetAllAsync();
            return groups.Select(group => new GetGroupDto
            {
                GroupId = group.GroupId,
                Name = group.Name,
                Description = group.Description,
                Deleted = group.Deleted,
                //UserGroups = group.UserGroups.Select(ug => new GetUserGroupDto
                //{
                //    UserId = ug.UserId,
                //    GroupId = ug.GroupId,
                //    PermissionId = ug.PermissionId
                //}).ToList(),
                //CustomerGroups = group.CustomerGroups.Select(cg => new GetCustomerGroupDto
                //{
                //    CustomerId = cg.CustomerId,
                //    GroupId = cg.GroupId,
                //    AssignedOn = cg.AssignedOn,
                //    Role = cg.Role,
                //    Status = cg.Status
                //}).ToList()
            }).ToList();
        }

        public async Task<int> CreateGroupAsync(CreateGroupDto groupDto)
        {
            var group = new Group
            {
                Name = groupDto.Name,
                Description = groupDto.Description,
                Deleted = false
            };

            await _groupRepository.AddAsync(group);

            return group.GroupId;
        }

        public async Task UpdateGroupAsync(int groupId, UpdateGroupDto groupDto)
        {
            var group = await _groupRepository.GetByIdAsync(groupId)
                       ?? throw new Exception("Group not found");

            group.Name = groupDto.Name;
            group.Description = groupDto.Description;
            group.Deleted = groupDto.Deleted;

            await _groupRepository.UpdateAsync(group);
        }

        public async Task DeleteGroupAsync(int groupId)
        {
            await _groupRepository.DeleteAsync(groupId);
        }
    }
}
