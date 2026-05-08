using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.MonetaryValue;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Vehicles;

namespace ProducingAPI.Controllers.Entity.Asset.Vehicles
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonetaryValuesController : ControllerBase
    {
        private readonly IMonetaryValueService _monetaryValueService;

        public MonetaryValuesController(IMonetaryValueService monetaryValueService)
        {
            _monetaryValueService = monetaryValueService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMonetaryValues()
        {
            var values = await _monetaryValueService.GetAllMonetaryValuesAsync();
            return Ok(values);
        }

        [HttpGet("{monetaryValueId}")]
        public async Task<IActionResult> GetMonetaryValueById(int monetaryValueId)
        {
            var value = await _monetaryValueService.GetMonetaryValueByIdAsync(monetaryValueId);
            return Ok(value);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMonetaryValue([FromBody] CreateMonetaryValueDto valueDto)
        {
            var createdMonetaryValueId = await _monetaryValueService.CreateMonetaryValueAsync(valueDto);
            return CreatedAtAction(nameof(GetMonetaryValueById), new { monetaryValueId = createdMonetaryValueId }, valueDto);
        }

        [HttpPut("{monetaryValueId}")]
        public async Task<IActionResult> UpdateMonetaryValue(int monetaryValueId, [FromBody] UpdateMonetaryValueDto valueDto)
        {
            await _monetaryValueService.UpdateMonetaryValueAsync(monetaryValueId, valueDto);
            return NoContent();
        }

        [HttpDelete("{monetaryValueId}")]
        public async Task<IActionResult> DeleteMonetaryValue(int monetaryValueId)
        {
            await _monetaryValueService.DeleteMonetaryValueAsync(monetaryValueId);
            return NoContent();
        }
    }
}
