using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Groups.UserGroup;
using ProducingAPI.Core.Services.Entities.Interfaces.Groups;

namespace ProducingAPI.Controllers.Entity.Groups
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserGroupsController : ControllerBase
    {
        private readonly IUserGroupService _userGroupService;

        public UserGroupsController(IUserGroupService userGroupService)
        {
            _userGroupService = userGroupService;
        }

        [HttpGet("{userId}/{groupId}")]
        public async Task<IActionResult> GetUserGroup(string userId, int groupId)
        {
            var userGroup = await _userGroupService.GetUserGroupAsync(userId, groupId);
            if (userGroup == null)
                return NotFound();

            return Ok(userGroup);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUserGroups()
        {
            var userGroups = await _userGroupService.GetAllUserGroupsAsync();
            return Ok(userGroups);
        }

        [HttpGet("byUser/{userId}")]
        public async Task<IActionResult> GetUserGroupsByUserId(string userId)
        {
            var userGroups = await _userGroupService.GetUserGroupsByUserIdAsync(userId);
            if (userGroups.Count == 0)
                return NotFound();

            return Ok(userGroups);
        }

        [HttpGet("byGroup/{groupId}")]
        public async Task<IActionResult> GetUserGroupsByGroupId(int groupId)
        {
            var userGroups = await _userGroupService.GetUserGroupsByGroupIdAsync(groupId);
            if (userGroups.Count == 0)
                return NotFound();

            return Ok(userGroups);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserGroup([FromBody] CreateUserGroupDto userGroupDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdUserGroup = await _userGroupService.CreateUserGroupAsync(userGroupDto);

            return CreatedAtAction(nameof(GetUserGroup),
                new { userId = createdUserGroup.UserId, groupId = createdUserGroup.GroupId },
                createdUserGroup);
        }

        [HttpPut("{userId}/{groupId}")]
        public async Task<IActionResult> UpdateUserGroup(string userId, int groupId, [FromBody] UpdateUserGroupDto userGroupDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _userGroupService.UpdateUserGroupAsync(userId, groupId, userGroupDto);

            return NoContent();
        }

        [HttpDelete("{userId}/{groupId}")]
        public async Task<IActionResult> DeleteUserGroup(string userId, int groupId)
        {
            await _userGroupService.DeleteUserGroupAsync(userId, groupId);
            return NoContent();
        }
    }
}
