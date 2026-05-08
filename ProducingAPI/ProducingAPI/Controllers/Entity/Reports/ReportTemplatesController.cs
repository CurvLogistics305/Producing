using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportTemplate;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;

namespace ProducingAPI.Controllers.Entity.Reports
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportTemplatesController(IReportTemplateService templateService) : ControllerBase
    {
        private readonly IReportTemplateService _templateService = templateService;

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportTemplateById(int id)
        {
            var template = await _templateService.GetByIdAsync(id);
            if (template == null)
                return NotFound();

            return Ok(template);
        }

        [HttpGet("ByReport/{reportId}")]
        public async Task<IActionResult> GetByReportId(int reportId)
        {
            var templates = await _templateService.GetByReportIdAsync(reportId);
            return Ok(templates);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReportTemplate([FromBody] CreateReportTemplateDto dto)
        {
            var templateId = await _templateService.CreateAsync(dto);
            var created = await _templateService.GetByIdAsync(templateId);

            return CreatedAtAction(nameof(GetReportTemplateById), new { id = templateId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReportTemplate(int id, [FromBody] UpdateReportTemplateDto dto)
        {
            await _templateService.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReportTemplate(int id)
        {
            await _templateService.DeleteAsync(id);
            return NoContent();
        }
    }
}
