using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Thresholds;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Thresholds;

namespace ProducingAPI.Controllers.Entity.Shipments.Thresholds
{
    [Route("api/[controller]")]
    [ApiController]
    public class ThresholdController : ControllerBase
    {
        private readonly IThresholdService _thresholdService;

        public ThresholdController(IThresholdService thresholdService)
        {
            _thresholdService = thresholdService;
        }

        [HttpGet("{thresholdId}")]
        public async Task<IActionResult> GetThresholdById(int thresholdId)
        {
            var threshold = await _thresholdService.GetThresholdByIdAsync(thresholdId);

            if (threshold == null)
                return NotFound();

            return Ok(threshold);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllThresholds()
        {
            var thresholds = await _thresholdService.GetAllThresholdsAsync();
            return Ok(thresholds);
        }

        [HttpPost]
        public async Task<IActionResult> CreateThreshold([FromBody] CreateThresholdDto thresholdDto)
        {
            var createdThresholdId = await _thresholdService.CreateThresholdAsync(thresholdDto);
            return CreatedAtAction(nameof(GetThresholdById), new { thresholdId = createdThresholdId }, thresholdDto);
        }

        [HttpPut("{thresholdId}")]
        public async Task<IActionResult> UpdateThreshold(int thresholdId, [FromBody] UpdateThresholdDto thresholdDto)
        {
            await _thresholdService.UpdateThresholdAsync(thresholdId, thresholdDto);
            return NoContent();
        }

        [HttpDelete("{thresholdId}")]
        public async Task<IActionResult> DeleteThreshold(int thresholdId)
        {
            await _thresholdService.DeleteThresholdAsync(thresholdId);
            return NoContent();
        }
    }
}
