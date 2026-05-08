using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportPermission;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;

namespace ProducingAPI.Controllers.Entity.Reports
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportPermissionsController(IReportPermissionService permissionService) : ControllerBase
    {
        private readonly IReportPermissionService _permissionService = permissionService;

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportPermissionById(int id)
        {
            var permission = await _permissionService.GetByIdAsync(id);
            if (permission == null)
                return NotFound();

            return Ok(permission);
        }

        [HttpGet("ByReport/{reportId}")]
        public async Task<IActionResult> GetByReportId(int reportId)
        {
            var permissions = await _permissionService.GetByReportIdAsync(reportId);
            return Ok(permissions);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReportPermission([FromBody] CreateReportPermissionDto dto)
        {
            var permissionId = await _permissionService.CreateAsync(dto);
            var created = await _permissionService.GetByIdAsync(permissionId);

            return CreatedAtAction(nameof(GetReportPermissionById), new { id = permissionId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReportPermission(int id, [FromBody] UpdateReportPermissionDto dto)
        {
            await _permissionService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReportPermission(int id)
        {
            await _permissionService.DeleteAsync(id);
            return NoContent();
        }
    }
}
