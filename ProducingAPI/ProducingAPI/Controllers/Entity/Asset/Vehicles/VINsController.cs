using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.VIN;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles;

namespace ProducingAPI.Controllers.Entity.Asset.Vehicles
{
    [Route("api/[controller]")]
    [ApiController]
    public class VINsController : ControllerBase
    {
        private readonly IVINService _vinService;

        public VINsController(IVINService vinService)
        {
            _vinService = vinService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllVins()
        {
            var vins = await _vinService.GetAllVinsAsync();
            return Ok(vins);
        }

        [HttpGet("{vinId}")]
        public async Task<IActionResult> GetVinById(int vinId)
        {
            var vin = await _vinService.GetVinByIdAsync(vinId);
            return Ok(vin);
        }

        [HttpPost]
        public async Task<IActionResult> CreateVin([FromBody] CreateVinDto vinDto)
        {
            var createdVINId = await _vinService.CreateVinAsync(vinDto);
            return CreatedAtAction(nameof(GetVinById), new { vinId = createdVINId }, vinDto);
        }

        [HttpPut("{vinId}")]
        public async Task<IActionResult> UpdateVin(int vinId, [FromBody] UpdateVinDto vinDto)
        {
            await _vinService.UpdateVinAsync(vinId, vinDto);
            return NoContent();
        }

        [HttpDelete("{vinId}")]
        public async Task<IActionResult> DeleteVin(int vinId)
        {
            await _vinService.DeleteVinAsync(vinId);
            return NoContent();
        }
    }

}
