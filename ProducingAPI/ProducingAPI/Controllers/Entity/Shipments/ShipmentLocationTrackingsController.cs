using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentLocationTracking;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentLocationTrackingsController : ControllerBase
    {
        private readonly IShipmentLocationTrackingService _shipmentLocationTrackingService;

        public ShipmentLocationTrackingsController(IShipmentLocationTrackingService shipmentLocationTrackingService)
        {
            _shipmentLocationTrackingService = shipmentLocationTrackingService;
        }

        [HttpGet("{shipmentLocationTrackingId}")]
        public async Task<IActionResult> GetShipmentLocationTrackingById(int shipmentLocationTrackingId)
        {
            var shipmentLocationTracking = await _shipmentLocationTrackingService.GetShipmentLocationTrackingByIdAsync(shipmentLocationTrackingId);

            if (shipmentLocationTracking == null)
                return NotFound();

            return Ok(shipmentLocationTracking);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShipmentLocationTrackings()
        {
            var shipmentLocationTrackings = await _shipmentLocationTrackingService.GetAllShipmentLocationTrackingsAsync();
            return Ok(shipmentLocationTrackings);
        }

        [HttpPost]
        public async Task<IActionResult> CreateShipmentLocationTracking([FromBody] CreateShipmentLocationTrackingDto shipmentLocationTrackingDto)
        {
            var createdShipmentLocationTrackingId = await _shipmentLocationTrackingService.CreateShipmentLocationTrackingAsync(shipmentLocationTrackingDto);
            return CreatedAtAction(nameof(GetShipmentLocationTrackingById), new { shipmentLocationTrackingId = shipmentLocationTrackingDto.ProviderName }, shipmentLocationTrackingDto);
        }

        [HttpPut("{shipmentLocationTrackingId}")]
        public async Task<IActionResult> UpdateShipmentLocationTracking(int shipmentLocationTrackingId, [FromBody] UpdateShipmentLocationTrackingDto shipmentLocationTrackingDto)
        {
            await _shipmentLocationTrackingService.UpdateShipmentLocationTrackingAsync(shipmentLocationTrackingId, shipmentLocationTrackingDto);
            return NoContent();
        }

        [HttpDelete("{shipmentLocationTrackingId}")]
        public async Task<IActionResult> DeleteShipmentLocationTracking(int shipmentLocationTrackingId)
        {
            await _shipmentLocationTrackingService.DeleteShipmentLocationTrackingAsync(shipmentLocationTrackingId);
            return NoContent();
        }
    }
}
