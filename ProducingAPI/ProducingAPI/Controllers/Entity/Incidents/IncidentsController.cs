using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Incidents;
using ProducingAPI.Core.Services.Entities.Interfaces.Incidents;

namespace ProducingAPI.Controllers.Entity.Incidents
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentsController : ControllerBase
    {
        private readonly IIncidentService _incidentService;

        public IncidentsController(IIncidentService incidentService)
        {
            _incidentService = incidentService;
        }

        [HttpGet("{incidentId}")]
        public async Task<IActionResult> GetIncidentById(int incidentId)
        {
            var incident = await _incidentService.GetIncidentByIdAsync(incidentId);

            if (incident == null)
                return NotFound();

            return Ok(incident);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllIncidents()
        {
            var incidents = await _incidentService.GetAllIncidentsAsync();
            return Ok(incidents);
        }

        [HttpPost]
        public async Task<IActionResult> CreateIncident([FromBody] CreateIncidentDto incidentDto)
        {
            var createdIncidentId = await _incidentService.CreateIncidentAsync(incidentDto);
            return CreatedAtAction(nameof(GetIncidentById), new { incidentId = createdIncidentId }, incidentDto);
        }

        [HttpPut("{incidentId}")]
        public async Task<IActionResult> UpdateIncident(int incidentId, [FromBody] UpdateIncidentDto incidentDto)
        {
            await _incidentService.UpdateIncidentAsync(incidentId, incidentDto);
            return NoContent();
        }

        [HttpDelete("{incidentId}")]
        public async Task<IActionResult> DeleteIncident(int incidentId)
        {
            await _incidentService.DeleteIncidentAsync(incidentId);
            return NoContent();
        }
    }
}
