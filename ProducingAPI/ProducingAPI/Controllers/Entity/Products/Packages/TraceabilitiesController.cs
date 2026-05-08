using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.Traceability;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;

namespace ProducingAPI.Controllers.Entity.Products.Packages
{
    [Route("api/[controller]")]
    [ApiController]
    public class TraceabilitiesController(ITraceabilityService traceabilityService) : ControllerBase
    {
        private readonly ITraceabilityService _traceabilityService = traceabilityService;

        [HttpGet("{traceabilityId}")]
        public async Task<IActionResult> GetTraceabilityById(int traceabilityId)
        {
            var traceability = await _traceabilityService.GetTraceabilityByIdAsync(traceabilityId);

            if (traceability == null)
                return NotFound();

            return Ok(traceability);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTraceabilities()
        {
            var traceabilities = await _traceabilityService.GetAllTraceabilitiesAsync();
            return Ok(traceabilities);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTraceability([FromBody] CreateTraceabilityDto traceabilityDto)
        {
            var createdTraceabilityId = await _traceabilityService.CreateTraceabilityAsync(traceabilityDto);
            var createdTraceability = await _traceabilityService.GetTraceabilityByIdAsync(createdTraceabilityId);
            return CreatedAtAction(nameof(GetTraceabilityById), new { traceabilityId = createdTraceabilityId }, createdTraceability);
        }

        [HttpPut("{traceabilityId}")]
        public async Task<IActionResult> UpdateTraceability(int traceabilityId, [FromBody] UpdateTraceabilityDto traceabilityDto)
        {
            await _traceabilityService.UpdateTraceabilityAsync(traceabilityId, traceabilityDto);
            return NoContent();
        }

        [HttpDelete("{traceabilityId}")]
        public async Task<IActionResult> DeleteTraceability(int traceabilityId)
        {
            await _traceabilityService.DeleteTraceabilityAsync(traceabilityId);
            return NoContent();
        }
    }
}
