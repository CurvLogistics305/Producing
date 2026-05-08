using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Temperatures;
using ProducingAPI.Core.Services.Entities.Interfaces.Temperatures;

namespace ProducingAPI.Controllers.Entity.Temperatures
{
    [Route("api/[controller]")]
    [ApiController]
    public class TemperaturesController(ITemperatureService temperatureService) : ControllerBase
    {
        private readonly ITemperatureService _temperatureService = temperatureService;

        [HttpGet("{temperatureId}")]
        public async Task<IActionResult> GetTemperatureById(int temperatureId)
        {
            var temperature = await _temperatureService.GetTemperatureByIdAsync(temperatureId);

            if (temperature == null)
                return NotFound();

            return Ok(temperature);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTemperatures()
        {
            var temperatures = await _temperatureService.GetAllTemperaturesAsync();
            return Ok(temperatures);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTemperature([FromBody] CreateTemperatureDto temperatureDto)
        {
            var createdTemperatureId = await _temperatureService.CreateTemperatureAsync(temperatureDto);
            var createdTemperature = await _temperatureService.GetTemperatureByIdAsync(createdTemperatureId);
            return CreatedAtAction(nameof(GetTemperatureById), new { temperatureId = createdTemperatureId }, createdTemperature);
        }

        [HttpPut("{temperatureId}")]
        public async Task<IActionResult> UpdateTemperature(int temperatureId, [FromBody] UpdateTemperatureDto temperatureDto)
        {
            await _temperatureService.UpdateTemperatureAsync(temperatureId, temperatureDto);
            return NoContent();
        }

        [HttpDelete("{temperatureId}")]
        public async Task<IActionResult> DeleteTemperature(int temperatureId)
        {
            await _temperatureService.DeleteTemperatureAsync(temperatureId);
            return NoContent();
        }
    }
}
