using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations.QueryParameters;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;

namespace ProducingAPI.Controllers.Entity.Locations
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationsController(ILocationService locationService) : ControllerBase
    {
        private readonly ILocationService _locationService = locationService;

        [HttpGet("{locationId}")]
        public async Task<IActionResult> GetLocationById(int locationId)
        {
            var location = await _locationService.GetLocationByIdAsync(locationId);

            if (location == null)
                return NotFound();

            return Ok(location);
        }
        
        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedLocations([FromQuery] LocationQueryParameters parameters)
        {
            var result = await _locationService.GetLocationsPaginatedAsync(parameters);
            return Ok(result);
        }

        //NOTE: To be removed
        [HttpGet]
        public async Task<IActionResult> GetAllLocations()
        {
            var locations = await _locationService.GetAllLocationsAsync();
            return Ok(locations);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLocation([FromBody] CreateLocationDto locationDto)
        {
            var createdLocationId = await _locationService.CreateLocationAsync(locationDto);
            var createdLocation = await _locationService.GetLocationByIdAsync(createdLocationId);

            return CreatedAtAction(nameof(GetLocationById), new { locationId = createdLocationId }, createdLocation);
        }

        [HttpPut("{locationId}")]
        public async Task<IActionResult> UpdateLocation(int locationId, [FromBody] UpdateLocationDto locationDto)
        {
            await _locationService.UpdateLocationAsync(locationId, locationDto);
            return NoContent();
        }

        [HttpDelete("{locationId}")]
        public async Task<IActionResult> DeleteLocation(int locationId)
        {
            await _locationService.DeleteLocationAsync(locationId);
            return NoContent();
        }
    }
}
