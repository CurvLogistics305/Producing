using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportContracts_SQL;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportVersion;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;
using ProducingAPI.Core.Services.Entities.ReportsSQLBuilder;

namespace ProducingAPI.Controllers.Entity.Reports
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportVersionsController(IReportVersionService reportVersionService,
        IReportExecutionService reportExecutionService) : ControllerBase
    {
        private readonly IReportVersionService _reportVersionService = reportVersionService;
        private readonly IReportExecutionService _reportExecutionService = reportExecutionService;

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportVersionById(int id)
        {
            var reportVersion = await _reportVersionService.GetByIdAsync(id);
            if (reportVersion == null)
                return NotFound();

            return Ok(reportVersion);
        }

        [HttpGet("ByReport/{reportId}")]
        public async Task<IActionResult> GetByReportId(int reportId)
        {
            var reportVersions = await _reportVersionService.GetByReportIdAsync(reportId);
            return Ok(reportVersions);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReportVersion([FromBody] CreateReportVersionDto dto)
        {
            var reportVersionId = await _reportVersionService.CreateAsync(dto);
            var createdReportVersion = await _reportVersionService.GetByIdAsync(reportVersionId);

            return CreatedAtAction(nameof(GetReportVersionById), new { id = reportVersionId }, createdReportVersion);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReportVersion(int id, [FromBody] UpdateReportVersionDto dto)
        {
            await _reportVersionService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReportVersion(int id)
        {
            await _reportVersionService.DeleteAsync(id);
            return NoContent();
        }

        //[HttpPost("{datasetId}/apply-filters")]
        //public IActionResult ApplyFilters(Guid datasetId, [FromBody] List<FilterDef> filters)
        //{
        //    var result = _reportVersionService.ApplyFilters(datasetId, filters);
        //    return Ok(result);
        //}

        //var userId = HttpContext.User?.FindFirst("sub")?.Value ?? "system";

        [HttpPost("{datasetId}/apply-filters")]
        public IActionResult ApplyFilters(string userId, Guid datasetId, [FromBody] List<FilterDef> filters)
        {
            var result = _reportVersionService.ApplyFilters(userId, datasetId, filters);
            return Ok(result);
        }

        [HttpPost("{reportId}/preview-definition")]
        public async Task<IActionResult> PreviewDefinition(
            int reportId,
            [FromBody] ReportQueryDefinition definition,
            [FromQuery] string userId)
        {
            if (string.IsNullOrWhiteSpace(definition.From))
                return BadRequest("Missing FROM table.");

            var result = await _reportExecutionService.PreviewDefinitionAsync(reportId, definition, userId);
            return Ok(result);
        }
    }
}
