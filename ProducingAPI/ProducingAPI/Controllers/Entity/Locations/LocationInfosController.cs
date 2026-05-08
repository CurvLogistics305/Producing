using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations.LocationInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;

namespace ProducingAPI.Controllers.Entity.Locations
{
    [Route("api/[controller]")]
    [ApiController]
    public class LocationInfosController(ILocationInfoService locationInfoService) : ControllerBase
    {
        private readonly ILocationInfoService _locationInfoService = locationInfoService;

        [HttpGet("{locationInfoId}")]
        public async Task<IActionResult> GetLocationInfoById(int locationInfoId)
        {
            var locationInfo = await _locationInfoService.GetLocationInfoByIdAsync(locationInfoId);

            if (locationInfo == null)
                return NotFound();

            return Ok(locationInfo);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLocationInfos()
        {
            var locationInfos = await _locationInfoService.GetAllLocationInfosAsync();
            return Ok(locationInfos);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLocationInfo([FromBody] CreateLocationInfoDto locationInfoDto)
        {
            var createdLocationInfoId = await _locationInfoService.CreateLocationInfoAsync(locationInfoDto);
            var createdLocationInfo = await _locationInfoService.GetLocationInfoByIdAsync(createdLocationInfoId);

            return CreatedAtAction(nameof(GetLocationInfoById), new { locationInfoId = createdLocationInfoId }, createdLocationInfo);
        }

        [HttpPut("{locationInfoId}")]
        public async Task<IActionResult> UpdateLocationInfo(int locationInfoId, [FromBody] UpdateLocationInfoDto locationInfoDto)
        {
            await _locationInfoService.UpdateLocationInfoAsync(locationInfoId, locationInfoDto);
            return NoContent();
        }

        [HttpDelete("{locationInfoId}")]
        public async Task<IActionResult> DeleteLocationInfo(int locationInfoId)
        {
            await _locationInfoService.DeleteLocationInfoAsync(locationInfoId);
            return NoContent();
        }
    }
}
