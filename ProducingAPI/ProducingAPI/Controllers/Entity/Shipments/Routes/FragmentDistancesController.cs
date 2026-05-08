using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.FragmentDistance;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [ApiController]
    [Route("api/[controller]")]
    public class FragmentDistancesController : ControllerBase
    {
        private readonly IFragmentDistanceService _fragmentDistanceService;

        public FragmentDistancesController(IFragmentDistanceService fragmentDistanceService)
        {
            _fragmentDistanceService = fragmentDistanceService;
        }

        [HttpGet("{fragmentDistanceId}")]
        public async Task<IActionResult> GetFragmentDistanceById(int fragmentDistanceId)
        {
            var fragmentDistance = await _fragmentDistanceService.GetFragmentDistanceByIdAsync(fragmentDistanceId);

            if (fragmentDistance == null)
                return NotFound();

            return Ok(fragmentDistance);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFragmentDistances()
        {
            var fragmentDistances = await _fragmentDistanceService.GetAllFragmentDistancesAsync();
            return Ok(fragmentDistances);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFragmentDistance([FromBody] CreateFragmentDistanceDto fragmentDistanceDto)
        {
            var createdFragmentDistanceId = await _fragmentDistanceService.CreateFragmentDistanceAsync(fragmentDistanceDto);
            return CreatedAtAction(nameof(GetFragmentDistanceById), new { fragmentDistanceId = createdFragmentDistanceId }, fragmentDistanceDto);
        }

        [HttpPut("{fragmentDistanceId}")]
        public async Task<IActionResult> UpdateFragmentDistance(int fragmentDistanceId, [FromBody] UpdateFragmentDistanceDto fragmentDistanceDto)
        {
            await _fragmentDistanceService.UpdateFragmentDistanceAsync(fragmentDistanceId, fragmentDistanceDto);
            return NoContent();
        }

        [HttpDelete("{fragmentDistanceId}")]
        public async Task<IActionResult> DeleteFragmentDistance(int fragmentDistanceId)
        {
            await _fragmentDistanceService.DeleteFragmentDistanceAsync(fragmentDistanceId);
            return NoContent();
        }
    }
}
