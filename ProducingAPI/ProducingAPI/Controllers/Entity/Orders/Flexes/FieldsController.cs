using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.FlexAttribute.Field;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders.Flexes;

namespace ProducingAPI.Controllers.Entity.Orders.Flexes
{
    [Route("api/[controller]")]
    [ApiController]
    public class FieldsController : ControllerBase
    {
        private readonly IFieldService _fieldService;

        public FieldsController(IFieldService fieldService)
        {
            _fieldService = fieldService;
        }

        [HttpGet("{fieldId}")]
        public async Task<IActionResult> GetFieldById(int fieldId)
        {
            var field = await _fieldService.GetFieldByIdAsync(fieldId);

            if (field == null)
                return NotFound();

            return Ok(field);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFields()
        {
            var fields = await _fieldService.GetAllFieldsAsync();
            return Ok(fields);
        }

        [HttpPost]
        public async Task<IActionResult> CreateField([FromBody] CreateFieldDto fieldDto)
        {
            var createdFieldId = await _fieldService.CreateFieldAsync(fieldDto);
            return CreatedAtAction(nameof(GetFieldById), new { fieldId = createdFieldId }, fieldDto);
        }

        [HttpPut("{fieldId}")]
        public async Task<IActionResult> UpdateField(int fieldId, [FromBody] UpdateFieldDto fieldDto)
        {
            await _fieldService.UpdateFieldAsync(fieldId, fieldDto);
            return NoContent();
        }

        [HttpDelete("{fieldId}")]
        public async Task<IActionResult> DeleteField(int fieldId)
        {
            await _fieldService.DeleteFieldAsync(fieldId);
            return NoContent();
        }
    }
}
