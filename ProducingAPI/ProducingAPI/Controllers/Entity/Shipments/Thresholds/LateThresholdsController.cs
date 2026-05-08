using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Thresholds.LateThreshold;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Thresholds;

namespace ProducingAPI.Controllers.Entity.Shipments.Thresholds
{
    [Route("api/[controller]")]
    [ApiController]
    public class LateThresholdsController : ControllerBase
    {
        private readonly ILateThresholdService _lateThresholdService;

        public LateThresholdsController(ILateThresholdService lateThresholdService)
        {
            _lateThresholdService = lateThresholdService;
        }

        [HttpGet("{lateThresholdId}")]
        public async Task<IActionResult> GetLateThresholdById(int lateThresholdId)
        {
            var lateThreshold = await _lateThresholdService.GetLateThresholdByIdAsync(lateThresholdId);

            if (lateThreshold == null)
                return NotFound();

            return Ok(lateThreshold);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLateThresholds()
        {
            var lateThresholds = await _lateThresholdService.GetAllLateThresholdsAsync();
            return Ok(lateThresholds);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLateThreshold([FromBody] CreateLateThresholdDto lateThresholdDto)
        {
            var createdLateThresholdId = await _lateThresholdService.CreateLateThresholdAsync(lateThresholdDto);
            return CreatedAtAction(nameof(GetLateThresholdById), new { lateThresholdId = createdLateThresholdId }, lateThresholdDto);
        }

        [HttpPut("{lateThresholdId}")]
        public async Task<IActionResult> UpdateLateThreshold(int lateThresholdId, [FromBody] UpdateLateThresholdDto lateThresholdDto)
        {
            await _lateThresholdService.UpdateLateThresholdAsync(lateThresholdId, lateThresholdDto);
            return NoContent();
        }

        [HttpDelete("{lateThresholdId}")]
        public async Task<IActionResult> DeleteLateThreshold(int lateThresholdId)
        {
            await _lateThresholdService.DeleteLateThresholdAsync(lateThresholdId);
            return NoContent();
        }
    }
}
