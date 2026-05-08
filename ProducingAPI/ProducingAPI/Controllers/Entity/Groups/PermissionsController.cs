using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Groups.Permission;
using ProducingAPI.Core.Services.Entities.Interfaces.Groups;

namespace ProducingAPI.Controllers.Entity.Groups
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissionsController : ControllerBase
    {
        private readonly IPermissionService _permissionService;

        public PermissionsController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        [HttpGet("{permissionId}")]
        public async Task<IActionResult> GetPermissionById(int permissionId)
        {
            var permission = await _permissionService.GetPermissionByIdAsync(permissionId);

            if (permission == null)
                return NotFound();

            return Ok(permission);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPermissions()
        {
            var permissions = await _permissionService.GetAllPermissionsAsync();
            return Ok(permissions);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePermission([FromBody] CreatePermissionDto permissionDto)
        {
            var createdPermissionId = await _permissionService.CreatePermissionAsync(permissionDto);
            return CreatedAtAction(nameof(GetPermissionById), new { permissionId = createdPermissionId }, permissionDto);
        }

        [HttpPut("{permissionId}")]
        public async Task<IActionResult> UpdatePermission(int permissionId, [FromBody] UpdatePermissionDto permissionDto)
        {
            await _permissionService.UpdatePermissionAsync(permissionId, permissionDto);
            return NoContent();
        }

        [HttpDelete("{permissionId}")]
        public async Task<IActionResult> DeletePermission(int permissionId)
        {
            await _permissionService.DeletePermissionAsync(permissionId);
            return NoContent();
        }
    }
}
