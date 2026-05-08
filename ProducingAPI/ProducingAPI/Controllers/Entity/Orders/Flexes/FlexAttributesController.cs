using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.FlexAttribute;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders.Flexes;

namespace ProducingAPI.Controllers.Entity.Orders.Flexes
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlexAttributesController(IFlexAttributeService flexAttributeService) : ControllerBase
    {
        private readonly IFlexAttributeService _flexAttributeService = flexAttributeService;

        [HttpGet("{flexAttributeId}")]
        public async Task<IActionResult> GetFlexAttributeById(int flexAttributeId)
        {
            var flexAttribute = await _flexAttributeService.GetFlexAttributeByIdAsync(flexAttributeId);

            if (flexAttribute == null)
                return NotFound();

            return Ok(flexAttribute);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFlexAttributes()
        {
            var flexAttributes = await _flexAttributeService.GetAllFlexAttributesAsync();
            return Ok(flexAttributes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateFlexAttribute([FromBody] CreateFlexAttributeDto flexAttributeDto)
        {
            var createdFlexAttributeId = await _flexAttributeService.CreateFlexAttributeAsync(flexAttributeDto);
            return CreatedAtAction(nameof(GetFlexAttributeById), new { flexAttributeId = createdFlexAttributeId }, flexAttributeDto);
        }

        [HttpPut("{flexAttributeId}")]
        public async Task<IActionResult> UpdateFlexAttribute(int flexAttributeId, [FromBody] UpdateFlexAttributeDto flexAttributeDto)
        {
            await _flexAttributeService.UpdateFlexAttributeAsync(flexAttributeId, flexAttributeDto);
            return NoContent();
        }

        [HttpDelete("{flexAttributeId}")]
        public async Task<IActionResult> DeleteFlexAttribute(int flexAttributeId)
        {
            await _flexAttributeService.DeleteFlexAttributeAsync(flexAttributeId);
            return NoContent();
        }
    }
}
