using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Groups;
using ProducingAPI.Core.Services.Entities.Interfaces.Groups;

namespace ProducingAPI.Controllers.Entity.Groups
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupsController(IGroupService groupService) : ControllerBase
    {
        private readonly IGroupService _groupService = groupService;

        [HttpGet("{groupId}")]
        public async Task<IActionResult> GetGroupById(int groupId)
        {
            var group = await _groupService.GetGroupByIdAsync(groupId);
            if (group == null) return NotFound();

            return Ok(group);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGroups()
        {
            var groups = await _groupService.GetAllGroupsAsync();
            return Ok(groups);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGroup([FromBody] CreateGroupDto groupDto)
        {
            var createdGroupId = await _groupService.CreateGroupAsync(groupDto);
            return CreatedAtAction(nameof(GetGroupById), new { groupId = createdGroupId }, groupDto);
        }

        [HttpPut("{groupId}")]
        public async Task<IActionResult> UpdateGroup(int groupId, [FromBody] UpdateGroupDto groupDto)
        {
            await _groupService.UpdateGroupAsync(groupId, groupDto);
            return NoContent();
        }

        [HttpDelete("{groupId}")]
        public async Task<IActionResult> DeleteGroup(int groupId)
        {
            await _groupService.DeleteGroupAsync(groupId);
            return NoContent();
        }
    }
}
