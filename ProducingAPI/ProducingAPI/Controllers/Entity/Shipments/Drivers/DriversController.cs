using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Drivers;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Drivers;

namespace ProducingAPI.Controllers.Entity.Shipments.Drivers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DriversController : ControllerBase
    {
        private readonly IDriverService _driverService;

        public DriversController(IDriverService driverService)
        {
            _driverService = driverService;
        }

        [HttpGet("{driverId}")]
        public async Task<IActionResult> GetDriverById(int driverId)
        {
            var driver = await _driverService.GetDriverByIdAsync(driverId);

            if (driver == null)
                return NotFound();

            return Ok(driver);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDrivers()
        {
            var drivers = await _driverService.GetAllDriversAsync();
            return Ok(drivers);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDriver([FromBody] CreateDriverDto driverDto)
        {
            await _driverService.CreateDriverAsync(driverDto);
            return CreatedAtAction(nameof(GetDriverById), new { driverId = driverDto.ContactInfoId }, driverDto);
        }

        [HttpPut("{driverId}")]
        public async Task<IActionResult> UpdateDriver(int driverId, [FromBody] UpdateDriverDto driverDto)
        {
            await _driverService.UpdateDriverAsync(driverId, driverDto);
            return NoContent();
        }

        [HttpDelete("{driverId}")]
        public async Task<IActionResult> DeleteDriver(int driverId)
        {
            await _driverService.DeleteDriverAsync(driverId);
            return NoContent();
        }
    }
}
