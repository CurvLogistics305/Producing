using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Temperatures.TemperatureStatus;
using ProducingAPI.Core.Services.Entities.Interfaces.Temperatures;

namespace ProducingAPI.Controllers.Entity.Temperatures
{
    [Route("api/[controller]")]
    [ApiController]
    public class TemperatureStatusesController(ITemperatureStatusService temperatureStatusService) : ControllerBase
    {
        private readonly ITemperatureStatusService _temperatureStatusService = temperatureStatusService;

        [HttpGet("{temperatureStatusId}")]
        public async Task<IActionResult> GetTemperatureStatusById(int temperatureStatusId)
        {
            var temperatureStatus = await _temperatureStatusService.GetTemperatureStatusByIdAsync(temperatureStatusId);

            if (temperatureStatus == null)
                return NotFound();

            return Ok(temperatureStatus);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTemperatureStatuses()
        {
            var temperatureStatuses = await _temperatureStatusService.GetAllTemperatureStatusesAsync();
            return Ok(temperatureStatuses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTemperatureStatus([FromBody] CreateTemperatureStatusDto temperatureStatusDto)
        {
            var createdTemperatureStatusId = await _temperatureStatusService.CreateTemperatureStatusAsync(temperatureStatusDto);
            //return CreatedAtAction(nameof(GetTemperatureStatusById), new { temperatureStatusId = createdTemperatureStatusId }, temperatureStatusDto);
            return Ok(createdTemperatureStatusId);
        }

        [HttpPut("{temperatureStatusId}")]
        public async Task<IActionResult> UpdateTemperatureStatus(int temperatureStatusId, [FromBody] UpdateTemperatureStatusDto temperatureStatusDto)
        {
            await _temperatureStatusService.UpdateTemperatureStatusAsync(temperatureStatusId, temperatureStatusDto);
            return NoContent();
        }

        [HttpDelete("{temperatureStatusId}")]
        public async Task<IActionResult> DeleteTemperatureStatus(int temperatureStatusId)
        {
            await _temperatureStatusService.DeleteTemperatureStatusAsync(temperatureStatusId);
            return NoContent();
        }
    }
}
