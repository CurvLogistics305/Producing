using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.Lane;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanesController(ILaneService laneService) : ControllerBase
    {
        private readonly ILaneService _laneService = laneService;

        [HttpGet("{laneId}")]
        public async Task<IActionResult> GetLaneById(int laneId)
        {
            var lane = await _laneService.GetLaneByIdAsync(laneId);

            if (lane == null)
                return NotFound();

            return Ok(lane);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLanes()
        {
            var lanes = await _laneService.GetAllLanesAsync();
            return Ok(lanes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLane([FromBody] CreateLaneDto laneDto)
        {
            var createdLaneId = await _laneService.CreateLaneAsync(laneDto);
            var createdLane = await _laneService.GetLaneByIdAsync(createdLaneId);

            return CreatedAtAction(nameof(GetLaneById), new { laneId = createdLaneId }, createdLane);
        }

        [HttpPut("{laneId}")]
        public async Task<IActionResult> UpdateLane(int laneId, [FromBody] UpdateLaneDto laneDto)
        {
            await _laneService.UpdateLaneAsync(laneId, laneDto);
            return NoContent();
        }

        [HttpDelete("{laneId}")]
        public async Task<IActionResult> DeleteLane(int laneId)
        {
            await _laneService.DeleteLaneAsync(laneId);
            return NoContent();
        }
    }
}
