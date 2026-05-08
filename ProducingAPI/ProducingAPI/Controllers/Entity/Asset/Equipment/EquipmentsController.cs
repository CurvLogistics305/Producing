using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset.Equipment;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset.Equipment;

namespace ProducingAPI.Controllers.Entity.Asset.Equipment
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentsController(IEquipmentService equipmentService) : ControllerBase
    {
        private readonly IEquipmentService _equipmentService = equipmentService;

        [HttpGet]
        public async Task<IActionResult> GetAllEquipments()
        {
            var equipments = await _equipmentService.GetAllEquipmentsAsync();
            return Ok(equipments);
        }

        [HttpGet("{equipmentId}")]
        public async Task<IActionResult> GetEquipmentById(int equipmentId)
        {
            var equipment = await _equipmentService.GetEquipmentByIdAsync(equipmentId);
            return Ok(equipment);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEquipment([FromBody] CreateEquipmentDto equipmentDto)
        {
            var createdEquipmentId = await _equipmentService.CreateEquipmentAsync(equipmentDto);
            var createdEquipment = await _equipmentService.GetEquipmentByIdAsync(createdEquipmentId);
            return CreatedAtAction(nameof(GetEquipmentById), new { equipmentId = createdEquipmentId }, createdEquipment);
        }

        [HttpPut("{equipmentId}")]
        public async Task<IActionResult> UpdateEquipment(int equipmentId, [FromBody] UpdateEquipmentDto equipmentDto)
        {
            await _equipmentService.UpdateEquipmentAsync(equipmentId, equipmentDto);
            return NoContent();
        }

        [HttpDelete("{equipmentId}")]
        public async Task<IActionResult> DeleteEquipment(int equipmentId)
        {
            await _equipmentService.DeleteEquipmentAsync(equipmentId);
            return NoContent();
        }
    }
}
