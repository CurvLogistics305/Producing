using ProducingAPI.Core.Domain.DTOs.Entities.Groups;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Groups
{
    public interface IGroupService
    {
        Task<List<GetGroupDto>> GetAllGroupsAsync();
        Task<GetGroupDto> GetGroupByIdAsync(int groupId);
        Task<int> CreateGroupAsync(CreateGroupDto groupDto);
        Task DeleteGroupAsync(int groupId);
        Task UpdateGroupAsync(int groupId, UpdateGroupDto groupDto);
    }
}
