using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Equipment.EquipmentAttribute;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Equipment;

namespace ProducingAPI.Controllers.Entity.Asset.Equipment
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentAttributesController(IEquipmentAttributeService equipmentAttributeService) : ControllerBase
    {
        private readonly IEquipmentAttributeService _equipmentAttributeService = equipmentAttributeService;

        [HttpGet]
        public async Task<IActionResult> GetAllEquipmentAttributes()
        {
            var attributes = await _equipmentAttributeService.GetAllEquipmentAttributesAsync();
            return Ok(attributes);
        }

        [HttpGet("{attributeId}")]
        public async Task<IActionResult> GetEquipmentAttributeById(int attributeId)
        {
            var attribute = await _equipmentAttributeService.GetEquipmentAttributeByIdAsync(attributeId);
            return Ok(attribute);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEquipmentAttribute([FromBody] CreateEquipmentAttributeDto attributeDto)
        {
            var createdEquipmentAttributeId = await _equipmentAttributeService.CreateEquipmentAttributeAsync(attributeDto);
            var createdEquipmentAttribute = await _equipmentAttributeService.GetEquipmentAttributeByIdAsync(createdEquipmentAttributeId);
            return CreatedAtAction(nameof(GetEquipmentAttributeById), new { attributeId = createdEquipmentAttributeId }, createdEquipmentAttribute);
        }

        [HttpPut("{attributeId}")]
        public async Task<IActionResult> UpdateEquipmentAttribute(int attributeId, [FromBody] UpdateEquipmentAttributeDto attributeDto)
        {
            await _equipmentAttributeService.UpdateEquipmentAttributeAsync(attributeId, attributeDto);
            return NoContent();
        }

        [HttpDelete("{attributeId}")]
        public async Task<IActionResult> DeleteEquipmentAttribute(int attributeId)
        {
            await _equipmentAttributeService.DeleteEquipmentAttributeAsync(attributeId);
            return NoContent();
        }
    }
}
