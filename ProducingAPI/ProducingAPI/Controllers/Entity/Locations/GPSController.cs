using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations.GPS;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;

namespace ProducingAPI.Controllers.Entity.Locations
{
    [ApiController]
    [Route("api/[controller]")]
    public class GPSController : ControllerBase
    {
        private readonly IGPSService _gpsService;

        public GPSController(IGPSService gpsService)
        {
            _gpsService = gpsService;
        }

        [HttpGet("{gpsId}")]
        public async Task<IActionResult> GetGpsById(int gpsId)
        {
            var gps = await _gpsService.GetGpsByIdAsync(gpsId);

            if (gps == null)
                return NotFound();

            return Ok(gps);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGps()
        {
            var gpsRecords = await _gpsService.GetAllGpsAsync();
            return Ok(gpsRecords);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGps([FromBody] CreateGPSDto gpsDto)
        {
            var createdGpsId = await _gpsService.CreateGpsAsync(gpsDto);
            return CreatedAtAction(nameof(GetGpsById), new { gpsId = createdGpsId }, gpsDto);
        }

        [HttpPut("{gpsId}")]
        public async Task<IActionResult> UpdateGps(int gpsId, [FromBody] UpdateGPSDto gpsDto)
        {
            await _gpsService.UpdateGpsAsync(gpsId, gpsDto);
            return NoContent();
        }

        [HttpDelete("{gpsId}")]
        public async Task<IActionResult> DeleteGps(int gpsId)
        {
            await _gpsService.DeleteGpsAsync(gpsId);
            return NoContent();
        }
    }
}
