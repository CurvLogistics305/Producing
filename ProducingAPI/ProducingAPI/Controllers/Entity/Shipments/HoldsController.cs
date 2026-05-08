using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Hold;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoldsController : ControllerBase
    {
        private readonly IHoldService _holdService;

        public HoldsController(IHoldService holdService)
        {
            _holdService = holdService;
        }

        [HttpGet("{holdId}")]
        public async Task<IActionResult> GetHoldById(string holdId)
        {
            var hold = await _holdService.GetHoldByIdAsync(holdId);

            if (hold == null)
                return NotFound();

            return Ok(hold);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHolds()
        {
            var holds = await _holdService.GetAllHoldsAsync();
            return Ok(holds);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHold([FromBody] CreateHoldDto holdDto)
        {
            var createdHoldId = await _holdService.CreateHoldAsync(holdDto);
            return CreatedAtAction(nameof(GetHoldById), new { holdId = holdDto.HoldId }, holdDto);
        }

        [HttpPut("{holdId}")]
        public async Task<IActionResult> UpdateHold(string holdId, [FromBody] UpdateHoldDto holdDto)
        {
            await _holdService.UpdateHoldAsync(holdId, holdDto);
            return NoContent();
        }

        [HttpDelete("{holdId}")]
        public async Task<IActionResult> DeleteHold(string holdId)
        {
            await _holdService.DeleteHoldAsync(holdId);
            return NoContent();
        }
    }
}
