using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Tracking;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;

namespace ProducingAPI.Controllers.Entity.Asset
{
    [Route("api/[controller]")]
    [ApiController]
    public class TrackingsController : ControllerBase
    {
        private readonly ITrackingService _trackingService;

        public TrackingsController(ITrackingService trackingService)
        {
            _trackingService = trackingService;
        }

        // GET: api/Trackings/{trackingId}
        [HttpGet("{trackingId}")]
        public async Task<IActionResult> GetTrackingById(int trackingId)
        {
            try
            {
                var tracking = await _trackingService.GetTrackingByIdAsync(trackingId);
                return Ok(tracking);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // GET: api/Trackings
        [HttpGet]
        public async Task<IActionResult> GetAllTrackings()
        {
            var trackings = await _trackingService.GetAllTrackingsAsync();
            return Ok(trackings);
        }

        // POST: api/Trackings
        [HttpPost]
        public async Task<IActionResult> CreateTracking([FromBody] CreateTrackingDto trackingDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdTrackingId = await _trackingService.CreateTrackingAsync(trackingDto);
                return CreatedAtAction(nameof(GetTrackingById), new { createdTrackingId }, trackingDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Trackings/{trackingId}
        [HttpPut("{trackingId}")]
        public async Task<IActionResult> UpdateTracking(int trackingId, [FromBody] UpdateTrackingDto trackingDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _trackingService.UpdateTrackingAsync(trackingId, trackingDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/Trackings/{trackingId}
        [HttpDelete("{trackingId}")]
        public async Task<IActionResult> DeleteTracking(int trackingId)
        {
            try
            {
                await _trackingService.DeleteTrackingAsync(trackingId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
