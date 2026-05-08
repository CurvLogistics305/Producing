using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.VehicleInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles;

namespace ProducingAPI.Controllers.Entity.Asset.Vehicles
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleInfosController : ControllerBase
    {
        private readonly IVehicleInfoService _vehicleInfoService;

        public VehicleInfosController(IVehicleInfoService vehicleInfoService)
        {
            _vehicleInfoService = vehicleInfoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllVehicleInfos()
        {
            var vehicles = await _vehicleInfoService.GetAllVehicleInfosAsync();
            return Ok(vehicles);
        }

        [HttpGet("{vehicleInfoId}")]
        public async Task<IActionResult> GetVehicleInfoById(int vehicleInfoId)
        {
            var vehicle = await _vehicleInfoService.GetVehicleInfoByIdAsync(vehicleInfoId);
            return Ok(vehicle);
        }

        [HttpPost]
        public async Task<IActionResult> CreateVehicleInfo([FromBody] CreateVehicleInfoDto vehicleDto)
        {
            var createdVehicleInfoId = await _vehicleInfoService.CreateVehicleInfoAsync(vehicleDto);
            return CreatedAtAction(nameof(GetVehicleInfoById), new { vehicleInfoId = createdVehicleInfoId }, vehicleDto);
        }

        [HttpPut("{vehicleInfoId}")]
        public async Task<IActionResult> UpdateVehicleInfo(int vehicleInfoId, [FromBody] UpdateVehicleInfoDto vehicleDto)
        {
            await _vehicleInfoService.UpdateVehicleInfoAsync(vehicleInfoId, vehicleDto);
            return NoContent();
        }

        [HttpDelete("{vehicleInfoId}")]
        public async Task<IActionResult> DeleteVehicleInfo(int vehicleInfoId)
        {
            await _vehicleInfoService.DeleteVehicleInfoAsync(vehicleInfoId);
            return NoContent();
        }
    }
}
