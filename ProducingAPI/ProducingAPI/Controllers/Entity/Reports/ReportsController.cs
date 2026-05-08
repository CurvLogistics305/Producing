using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportContracts_SQL;
using ProducingAPI.Core.Services.Entities.Implementations.Reports;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;
using ProducingAPI.Core.Services.Entities.ReportsSQLBuilder;

namespace ProducingAPI.Controllers.Entity.Reports
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController(IReportService reportService, IReportExecutionService reportExecutionService) : ControllerBase
    {
        private readonly IReportService _reportService = reportService;
        private readonly IReportExecutionService _reportExecutionService = reportExecutionService;

        [HttpGet("{reportId}")]
        public async Task<IActionResult> GetReportById(int reportId)
        {
            var report = await _reportService.GetReportByIdAsync(reportId);
            if (report == null)
                return NotFound();

            return Ok(report);
        }

        [HttpGet]
        public async Task<IActionResult> GetReports([FromQuery] ReportQueryParameters parameters)
        {
            var reports = await _reportService.GetReportsPaginatedAsync(parameters);
            return Ok(reports);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReport([FromBody] CreateReportDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var reportId = await _reportService.CreateReportAsync(dto);
            var createdReport = await _reportService.GetReportByIdAsync(reportId);

            return CreatedAtAction(nameof(GetReportById), new { reportId }, createdReport);
        }

        [HttpPut("{reportId}")]
        public async Task<IActionResult> UpdateReport(int reportId, [FromBody] UpdateReportDto dto)
        {
            await _reportService.UpdateReportAsync(reportId, dto);
            return NoContent();
        }

        [HttpDelete("{reportId}")]
        public async Task<IActionResult> DeleteReport(int reportId)
        {
            await _reportService.DeleteReportAsync(reportId);
            return NoContent();
        }

        [HttpPost("{reportId:int}/execute")]
        public async Task<ActionResult<ReportDefinitionModel>> Execute(
            int reportId,
            string userId,
            [FromBody] Dictionary<string, object?> runtimeParams,
            CancellationToken ct)
        {
            //var userId = HttpContext.User?.FindFirst("sub")?.Value ?? "system";
            var result = await _reportExecutionService.ExecuteAsync(reportId, userId, runtimeParams, ct);
            return Ok(result);
        }

        [HttpGet("{id}/parameters")]
        public async Task<ActionResult<List<ReportParameter>>> GetParameters(int id)
        {
            // For now, we can return static or hardcoded mock data.
            // Later, you’ll fetch it from DB.
            var mockParams = new List<ReportParameter>
            {
                new() {
                    ReportParameterId = 1,
                    ReportId = id,
                    Name = "i.ShipDate",
                    Label = "Ship Date",
                    Type = "date",
                    Operator = "between",
                    Required = true
                }
            };

            return Ok(mockParams);
        }
    }
}
