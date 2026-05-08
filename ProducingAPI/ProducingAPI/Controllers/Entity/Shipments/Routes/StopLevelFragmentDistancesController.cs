using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.StopLevelFragmentDistance;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [ApiController]
    [Route("api/[controller]")]
    public class StopLevelFragmentDistancesController : ControllerBase
    {
        private readonly IStopLevelFragmentDistanceService _stopLevelFragmentDistanceService;

        public StopLevelFragmentDistancesController(IStopLevelFragmentDistanceService stopLevelFragmentDistanceService)
        {
            _stopLevelFragmentDistanceService = stopLevelFragmentDistanceService;
        }

        [HttpGet("{stopLevelFragmentDistanceId}")]
        public async Task<IActionResult> GetStopLevelFragmentDistanceById(int stopLevelFragmentDistanceId)
        {
            var stopLevelFragmentDistance = await _stopLevelFragmentDistanceService.GetStopLevelFragmentDistanceByIdAsync(stopLevelFragmentDistanceId);

            if (stopLevelFragmentDistance == null)
                return NotFound();

            return Ok(stopLevelFragmentDistance);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStopLevelFragmentDistances()
        {
            var stopLevelFragmentDistances = await _stopLevelFragmentDistanceService.GetAllStopLevelFragmentDistancesAsync();
            return Ok(stopLevelFragmentDistances);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStopLevelFragmentDistance([FromBody] CreateStopLevelFragmentDistanceDto stopLevelFragmentDistanceDto)
        {
            var createdStopLevelFragmentDistanceId = await _stopLevelFragmentDistanceService.CreateStopLevelFragmentDistanceAsync(stopLevelFragmentDistanceDto);
            return CreatedAtAction(nameof(GetStopLevelFragmentDistanceById), new { stopLevelFragmentDistanceId = createdStopLevelFragmentDistanceId }, stopLevelFragmentDistanceDto);
        }

        [HttpPut("{stopLevelFragmentDistanceId}")]
        public async Task<IActionResult> UpdateStopLevelFragmentDistance(int stopLevelFragmentDistanceId, [FromBody] UpdateStopLevelFragmentDistanceDto stopLevelFragmentDistanceDto)
        {
            await _stopLevelFragmentDistanceService.UpdateStopLevelFragmentDistanceAsync(stopLevelFragmentDistanceId, stopLevelFragmentDistanceDto);
            return NoContent();
        }

        [HttpDelete("{stopLevelFragmentDistanceId}")]
        public async Task<IActionResult> DeleteStopLevelFragmentDistance(int stopLevelFragmentDistanceId)
        {
            await _stopLevelFragmentDistanceService.DeleteStopLevelFragmentDistanceAsync(stopLevelFragmentDistanceId);
            return NoContent();
        }
    }
}
