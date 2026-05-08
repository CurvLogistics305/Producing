using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RateRange;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [ApiController]
    [Route("api/[controller]")]
    public class RateRangesController : ControllerBase
    {
        private readonly IRateRangeService _rateRangeService;

        public RateRangesController(IRateRangeService rateRangeService)
        {
            _rateRangeService = rateRangeService;
        }

        [HttpGet("{rateRangeId}")]
        public async Task<IActionResult> GetRateRangeById(int rateRangeId)
        {
            var rateRange = await _rateRangeService.GetRateRangeByIdAsync(rateRangeId);

            if (rateRange == null)
                return NotFound();

            return Ok(rateRange);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRateRanges()
        {
            var rateRanges = await _rateRangeService.GetAllRateRangesAsync();
            return Ok(rateRanges);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRateRange([FromBody] CreateRateRangeDto rateRangeDto)
        {
            var createdRateRangeId = await _rateRangeService.CreateRateRangeAsync(rateRangeDto);
            return CreatedAtAction(nameof(GetRateRangeById), new { rateRangeId = createdRateRangeId }, rateRangeDto);
        }

        [HttpPut("{rateRangeId}")]
        public async Task<IActionResult> UpdateRateRange(int rateRangeId, [FromBody] UpdateRateRangeDto rateRangeDto)
        {
            await _rateRangeService.UpdateRateRangeAsync(rateRangeId, rateRangeDto);
            return NoContent();
        }

        [HttpDelete("{rateRangeId}")]
        public async Task<IActionResult> DeleteRateRange(int rateRangeId)
        {
            await _rateRangeService.DeleteRateRangeAsync(rateRangeId);
            return NoContent();
        }
    }
}
