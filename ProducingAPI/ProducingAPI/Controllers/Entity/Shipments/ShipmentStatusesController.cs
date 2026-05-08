using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentStatus;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentStatusController : ControllerBase
    {
        private readonly IShipmentStatusService _shipmentStatusService;

        public ShipmentStatusController(IShipmentStatusService shipmentStatusService)
        {
            _shipmentStatusService = shipmentStatusService;
        }

        [HttpGet("{shipmentStatusId}")]
        public async Task<IActionResult> GetShipmentStatusById(int shipmentStatusId)
        {
            var shipmentStatus = await _shipmentStatusService.GetShipmentStatusByIdAsync(shipmentStatusId);

            if (shipmentStatus == null)
                return NotFound();

            return Ok(shipmentStatus);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShipmentStatuses()
        {
            var shipmentStatuses = await _shipmentStatusService.GetAllShipmentStatusesAsync();
            return Ok(shipmentStatuses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateShipmentStatus([FromBody] CreateShipmentStatusDto shipmentStatusDto)
        {
            var createdShipmentStatusId = await _shipmentStatusService.CreateShipmentStatusAsync(shipmentStatusDto);
            return CreatedAtAction(nameof(GetShipmentStatusById), new { shipmentStatusId = createdShipmentStatusId }, shipmentStatusDto);
        }

        [HttpPut("{shipmentStatusId}")]
        public async Task<IActionResult> UpdateShipmentStatus(int shipmentStatusId, [FromBody] UpdateShipmentStatusDto shipmentStatusDto)
        {
            await _shipmentStatusService.UpdateShipmentStatusAsync(shipmentStatusId, shipmentStatusDto);
            return NoContent();
        }

        [HttpDelete("{shipmentStatusId}")]
        public async Task<IActionResult> DeleteShipmentStatus(int shipmentStatusId)
        {
            await _shipmentStatusService.DeleteShipmentStatusAsync(shipmentStatusId);
            return NoContent();
        }
    }
}
