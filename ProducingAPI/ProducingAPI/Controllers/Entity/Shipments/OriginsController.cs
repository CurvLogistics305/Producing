using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Origin;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class OriginsController(IOriginService originService) : ControllerBase
    {
        private readonly IOriginService _originService = originService;

        [HttpGet("{originId}")]
        public async Task<IActionResult> GetOriginById(int originId)
        {
            var origin = await _originService.GetOriginByIdAsync(originId);

            if (origin == null)
                return NotFound();

            return Ok(origin);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrigins()
        {
            var origins = await _originService.GetAllOriginsAsync();
            return Ok(origins);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrigin([FromBody] CreateOriginDto originDto)
        {
            var createdOriginId = await _originService.CreateOriginAsync(originDto);
            return CreatedAtAction(nameof(GetOriginById), new { originId = originDto.Name }, originDto);
        }

        [HttpPut("{originId}")]
        public async Task<IActionResult> UpdateOrigin(int originId, [FromBody] UpdateOriginDto originDto)
        {
            await _originService.UpdateOriginAsync(originId, originDto);
            return NoContent();
        }

        [HttpDelete("{originId}")]
        public async Task<IActionResult> DeleteOrigin(int originId)
        {
            await _originService.DeleteOriginAsync(originId);
            return NoContent();
        }
    }
}
