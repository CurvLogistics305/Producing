using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.SteamShipLine;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class SteamShipLineController : ControllerBase
    {
        private readonly ISteamShipLineService _steamShipLineService;

        public SteamShipLineController(ISteamShipLineService steamShipLineService)
        {
            _steamShipLineService = steamShipLineService;
        }

        [HttpGet("{steamShipLineId}")]
        public async Task<IActionResult> GetSteamShipLineById(int steamShipLineId)
        {
            var steamShipLine = await _steamShipLineService.GetSteamShipLineByIdAsync(steamShipLineId);

            if (steamShipLine == null)
                return NotFound();

            return Ok(steamShipLine);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSteamShipLines()
        {
            var steamShipLines = await _steamShipLineService.GetAllSteamShipLinesAsync();
            return Ok(steamShipLines);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSteamShipLine([FromBody] CreateSteamShipLineDto steamShipLineDto)
        {
            var createdSteamShipLineId = await _steamShipLineService.CreateSteamShipLineAsync(steamShipLineDto);
            return CreatedAtAction(nameof(GetSteamShipLineById), new { steamShipLineId = createdSteamShipLineId }, steamShipLineDto);
        }

        [HttpPut("{steamShipLineId}")]
        public async Task<IActionResult> UpdateSteamShipLine(int steamShipLineId, [FromBody] UpdateSteamShipLineDto steamShipLineDto)
        {
            await _steamShipLineService.UpdateSteamShipLineAsync(steamShipLineId, steamShipLineDto);
            return NoContent();
        }

        [HttpDelete("{steamShipLineId}")]
        public async Task<IActionResult> DeleteSteamShipLine(int steamShipLineId)
        {
            await _steamShipLineService.DeleteSteamShipLineAsync(steamShipLineId);
            return NoContent();
        }
    }
}
