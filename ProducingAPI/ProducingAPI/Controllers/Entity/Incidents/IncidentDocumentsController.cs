using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Incidents.IncidentDocument;
using ProducingAPI.Core.Services.Entities.Interfaces.Incidents;

namespace ProducingAPI.Controllers.Entity.Incidents
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentDocumentsController : ControllerBase
    {
        private readonly IIncidentDocumentService _incidentDocumentService;

        public IncidentDocumentsController(IIncidentDocumentService incidentDocumentService)
        {
            _incidentDocumentService = incidentDocumentService;
        }

        [HttpGet("{incidentDocumentId}")]
        public async Task<IActionResult> GetIncidentDocumentById(int incidentDocumentId)
        {
            var incidentDocument = await _incidentDocumentService.GetIncidentDocumentByIdAsync(incidentDocumentId);

            if (incidentDocument == null)
                return NotFound();

            return Ok(incidentDocument);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllIncidentDocuments()
        {
            var incidentDocuments = await _incidentDocumentService.GetAllIncidentDocumentsAsync();
            return Ok(incidentDocuments);
        }

        [HttpPost]
        public async Task<IActionResult> CreateIncidentDocument([FromBody] CreateIncidentDocumentDto incidentDocumentDto)
        {
            var createdIncidentDocumentId = await _incidentDocumentService.CreateIncidentDocumentAsync(incidentDocumentDto);
            return CreatedAtAction(nameof(GetIncidentDocumentById), new { incidentDocumentId = createdIncidentDocumentId }, incidentDocumentDto);
        }

        [HttpPut("{incidentDocumentId}")]
        public async Task<IActionResult> UpdateIncidentDocument(int incidentDocumentId, [FromBody] UpdateIncidentDocumentDto incidentDocumentDto)
        {
            await _incidentDocumentService.UpdateIncidentDocumentAsync(incidentDocumentId, incidentDocumentDto);
            return NoContent();
        }

        [HttpDelete("{incidentDocumentId}")]
        public async Task<IActionResult> DeleteIncidentDocument(int incidentDocumentId)
        {
            await _incidentDocumentService.DeleteIncidentDocumentAsync(incidentDocumentId);
            return NoContent();
        }
    }
}