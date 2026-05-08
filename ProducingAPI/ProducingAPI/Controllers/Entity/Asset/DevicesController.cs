using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Device;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;

namespace ProducingAPI.Controllers.Entity.Asset
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevicesController : ControllerBase
    {
        private readonly IDeviceService _deviceService;

        public DevicesController(IDeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        // GET: api/Devices
        [HttpGet]
        public async Task<IActionResult> GetAllDevices()
        {
            var devices = await _deviceService.GetAllDevicesAsync();
            return Ok(devices);
        }

        // GET: api/Devices/{deviceId}
        [HttpGet("{deviceId:guid}")]
        public async Task<IActionResult> GetDeviceById(Guid deviceId)
        {
            try
            {
                var device = await _deviceService.GetDeviceByIdAsync(deviceId);
                return Ok(device);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // POST: api/Devices
        [HttpPost]
        public async Task<IActionResult> CreateDevice([FromBody] CreateDeviceDto deviceDto)
        {
            try
            {
                var createdDeviceId = await _deviceService.CreateDeviceAsync(deviceDto);
                return CreatedAtAction(nameof(GetDeviceById), new { deviceId = createdDeviceId }, deviceDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Devices/{deviceId}
        [HttpPut("{deviceId:guid}")]
        public async Task<IActionResult> UpdateDevice(Guid deviceId, [FromBody] UpdateDeviceDto deviceDto)
        {
            try
            {
                await _deviceService.UpdateDeviceAsync(deviceId, deviceDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        // DELETE: api/Devices/{deviceId}
        [HttpDelete("{deviceId:guid}")]
        public async Task<IActionResult> DeleteDevice(Guid deviceId)
        {
            try
            {
                await _deviceService.DeletePackageAsync(deviceId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
