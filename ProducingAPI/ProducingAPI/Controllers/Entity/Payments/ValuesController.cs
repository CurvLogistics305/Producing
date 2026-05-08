using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Value;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;

namespace ProducingAPI.Controllers.Entity.Payments
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController(IValueService valueService) : ControllerBase
    {
        private readonly IValueService _valueService = valueService;

        [HttpGet("{valueId}")]
        public async Task<IActionResult> GetValueById(int valueId)
        {
            var value = await _valueService.GetValueByIdAsync(valueId);

            if (value == null)
                return NotFound();

            return Ok(value);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllValues()
        {
            var values = await _valueService.GetAllValuesAsync();
            return Ok(values);
        }

        [HttpPost]
        public async Task<IActionResult> CreateValue([FromBody] CreateValueDto valueDto)
        {
            var createdValueId = await _valueService.CreateValueAsync(valueDto);
            return CreatedAtAction(nameof(GetValueById), new { valueId = createdValueId }, valueDto);
        }

        [HttpPut("{valueId}")]
        public async Task<IActionResult> UpdateValue(int valueId, [FromBody] UpdateValueDto valueDto)
        {
            await _valueService.UpdateValueAsync(valueId, valueDto);
            return NoContent();
        }

        [HttpDelete("{valueId}")]
        public async Task<IActionResult> DeleteValue(int valueId)
        {
            await _valueService.DeleteValueAsync(valueId);
            return NoContent();
        }
    }
}
