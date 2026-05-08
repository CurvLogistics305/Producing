using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps.PickUpLocation;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps;

namespace ProducingAPI.Controllers.Entity.Shipments.PickUps
{
    [Route("api/[controller]")]
    [ApiController]
    public class PickUpLocationsController : ControllerBase
    {
        private readonly IPickUpLocationService _pickUpLocationService;

        public PickUpLocationsController(IPickUpLocationService pickUpLocationService)
        {
            _pickUpLocationService = pickUpLocationService;
        }

        [HttpGet("{pickUpLocationId}")]
        public async Task<IActionResult> GetPickUpLocationById(int pickUpLocationId)
        {
            var pickUpLocation = await _pickUpLocationService.GetPickUpLocationByIdAsync(pickUpLocationId);

            if (pickUpLocation == null)
                return NotFound();

            return Ok(pickUpLocation);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPickUpLocations()
        {
            var pickUpLocations = await _pickUpLocationService.GetAllPickUpLocationsAsync();
            return Ok(pickUpLocations);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePickUpLocation([FromBody] CreatePickUpLocationDto pickUpLocationDto)
        {
            var createdPickUpLocationId = await _pickUpLocationService.CreatePickUpLocationAsync(pickUpLocationDto);
            return CreatedAtAction(nameof(GetPickUpLocationById), new { pickUpLocationId = createdPickUpLocationId }, pickUpLocationDto);
        }

        [HttpPut("{pickUpLocationId}")]
        public async Task<IActionResult> UpdatePickUpLocation(int pickUpLocationId, [FromBody] UpdatePickUpLocationDto pickUpLocationDto)
        {
            await _pickUpLocationService.UpdatePickUpLocationAsync(pickUpLocationId, pickUpLocationDto);
            return NoContent();
        }

        [HttpDelete("{pickUpLocationId}")]
        public async Task<IActionResult> DeletePickUpLocation(int pickUpLocationId)
        {
            await _pickUpLocationService.DeletePickUpLocationAsync(pickUpLocationId);
            return NoContent();
        }
    }
}
