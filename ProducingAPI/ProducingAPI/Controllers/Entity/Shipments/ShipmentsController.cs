using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentsController : ControllerBase
    {
        private readonly IShipmentService _shipmentService;

        public ShipmentsController(IShipmentService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        [HttpGet("{shipmentId}")]
        public async Task<IActionResult> GetShipmentById(int shipmentId)
        {
            var shipment = await _shipmentService.GetShipmentByIdAsync(shipmentId);

            if (shipment == null)
                return NotFound();

            return Ok(shipment);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShipments()
        {
            var shipments = await _shipmentService.GetAllShipmentsAsync();
            return Ok(shipments);
        }

        [HttpPost]
        public async Task<IActionResult> CreateShipment([FromBody] CreateShipmentDto shipmentDto)
        {
            var createdShipmentId = await _shipmentService.CreateShipmentAsync(shipmentDto);
            return CreatedAtAction(nameof(GetShipmentById), new { shipmentId = createdShipmentId }, shipmentDto);
        }

        [HttpPut("{shipmentId}")]
        public async Task<IActionResult> UpdateShipment(int shipmentId, [FromBody] UpdateShipmentDto shipmentDto)
        {
            await _shipmentService.UpdateShipmentAsync(shipmentId, shipmentDto);
            return NoContent();
        }

        [HttpDelete("{shipmentId}")]
        public async Task<IActionResult> DeleteShipment(int shipmentId)
        {
            await _shipmentService.DeleteShipmentAsync(shipmentId);
            return NoContent();
        }
    }
}