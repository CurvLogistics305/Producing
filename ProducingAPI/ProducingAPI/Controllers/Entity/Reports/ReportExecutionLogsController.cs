using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportExecutionLog;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;

namespace ProducingAPI.Controllers.Entity.Reports
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportExecutionLogsController(IReportExecutionLogService logService) : ControllerBase
    {
        private readonly IReportExecutionLogService _logService = logService;

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExecutionLogById(int id)
        {
            var log = await _logService.GetByIdAsync(id);
            if (log == null)
                return NotFound();

            return Ok(log);
        }

        [HttpGet("ByReport/{reportId}")]
        public async Task<IActionResult> GetByReportId(int reportId)
        {
            var logs = await _logService.GetByReportIdAsync(reportId);
            return Ok(logs);
        }

        [HttpPost]
        public async Task<IActionResult> CreateExecutionLog([FromBody] CreateReportExecutionLogDto dto)
        {
            var logId = await _logService.CreateAsync(dto);
            var created = await _logService.GetByIdAsync(logId);

            return CreatedAtAction(nameof(GetExecutionLogById), new { id = logId }, created);
        }
    }
}
