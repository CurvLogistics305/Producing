using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentAttribute;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentAttributesController : ControllerBase
    {
        private readonly IShipmentAttributeService _shipmentAttributeService;

        public ShipmentAttributesController(IShipmentAttributeService shipmentAttributeService)
        {
            _shipmentAttributeService = shipmentAttributeService;
        }

        [HttpGet("{shipmentAttributeId}")]
        public async Task<IActionResult> GetShipmentAttributeById(int shipmentAttributeId)
        {
            var shipmentAttribute = await _shipmentAttributeService.GetShipmentAttributeByIdAsync(shipmentAttributeId);

            if (shipmentAttribute == null)
                return NotFound();

            return Ok(shipmentAttribute);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShipmentAttributes()
        {
            var shipmentAttributes = await _shipmentAttributeService.GetAllShipmentAttributesAsync();
            return Ok(shipmentAttributes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateShipmentAttribute([FromBody] CreateShipmentAttributeDto shipmentAttributeDto)
        {
            var createdShipmentAttributeId = await _shipmentAttributeService.CreateShipmentAttributeAsync(shipmentAttributeDto);
            return CreatedAtAction(nameof(GetShipmentAttributeById), new { shipmentAttributeId = createdShipmentAttributeId }, shipmentAttributeDto);
        }

        [HttpPut("{shipmentAttributeId}")]
        public async Task<IActionResult> UpdateShipmentAttribute(int shipmentAttributeId, [FromBody] UpdateShipmentAttributeDto shipmentAttributeDto)
        {
            await _shipmentAttributeService.UpdateShipmentAttributeAsync(shipmentAttributeId, shipmentAttributeDto);
            return NoContent();
        }

        [HttpDelete("{shipmentAttributeId}")]
        public async Task<IActionResult> DeleteShipmentAttribute(int shipmentAttributeId)
        {
            await _shipmentAttributeService.DeleteShipmentAttributeAsync(shipmentAttributeId);
            return NoContent();
        }
    }
}
