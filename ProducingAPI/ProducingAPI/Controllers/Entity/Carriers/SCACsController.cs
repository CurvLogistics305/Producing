using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.SCAC;
using ProducingAPI.Core.Services.Entities.Interfaces.Carriers;

namespace ProducingAPI.Controllers.Entity.Carriers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SCACsController : ControllerBase
    {
        private readonly ISCACService _scacService;

        public SCACsController(ISCACService scacService)
        {
            _scacService = scacService;
        }

        [HttpGet("{scacId}")]
        public async Task<IActionResult> GetScacById(string scacId)
        {
            var scac = await _scacService.GetScacByIdAsync(scacId);

            if (scac == null)
                return NotFound();

            return Ok(scac);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllScacs()
        {
            var scacs = await _scacService.GetAllScacsAsync();
            return Ok(scacs);
        }

        [HttpPost]
        public async Task<IActionResult> CreateScac([FromBody] CreateScacDto scacDto)
        {
            var createdScacId = await _scacService.CreateScacAsync(scacDto);
            return CreatedAtAction(nameof(GetScacById), new { scacId = createdScacId }, scacDto);
        }

        [HttpPut("{scacId}")]
        public async Task<IActionResult> UpdateScac(string scacId, [FromBody] UpdateScacDto scacDto)
        {
            await _scacService.UpdateScacAsync(scacId, scacDto);
            return NoContent();
        }

        [HttpDelete("{scacId}")]
        public async Task<IActionResult> DeleteScac(string scacId)
        {
            await _scacService.DeleteScacAsync(scacId);
            return NoContent();
        }
    }
}
