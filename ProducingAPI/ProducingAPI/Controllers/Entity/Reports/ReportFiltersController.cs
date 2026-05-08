using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportFilter;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;

namespace ProducingAPI.Controllers.Entity.Reports
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportFiltersController(IReportFilterService filterService) : ControllerBase
    {
        private readonly IReportFilterService _filterService = filterService;

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportFilterById(int id)
        {
            var filter = await _filterService.GetByIdAsync(id);
            if (filter == null)
                return NotFound();

            return Ok(filter);
        }

        [HttpGet("ByReport/{reportId}")]
        public async Task<IActionResult> GetByReportId(int reportId)
        {
            var filters = await _filterService.GetByReportIdAsync(reportId);
            return Ok(filters);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReportFilter([FromBody] CreateReportFilterDto dto)
        {
            var filterId = await _filterService.CreateAsync(dto);
            var created = await _filterService.GetByIdAsync(filterId);

            return CreatedAtAction(nameof(GetReportFilterById), new { id = filterId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReportFilter(int id, [FromBody] UpdateReportFilterDto dto)
        {
            await _filterService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReportFilter(int id)
        {
            await _filterService.DeleteAsync(id);
            return NoContent();
        }
    }
}
