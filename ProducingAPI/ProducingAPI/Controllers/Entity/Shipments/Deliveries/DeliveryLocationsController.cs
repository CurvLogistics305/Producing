using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries.DeliveryLocations;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries;

namespace ProducingAPI.Controllers.Entity.Shipments.Deliveries
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryLocationsController(IDeliveryLocationService deliveryLocationService) : ControllerBase
    {
        private readonly IDeliveryLocationService _deliveryLocationService = deliveryLocationService;

        [HttpGet("{deliveryLocationId}")]
        public async Task<IActionResult> GetDeliveryLocationById(int deliveryLocationId)
        {
            var deliveryLocation = await _deliveryLocationService.GetDeliveryLocationByIdAsync(deliveryLocationId);

            if (deliveryLocation == null)
                return NotFound();

            return Ok(deliveryLocation);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDeliveryLocations()
        {
            var deliveryLocations = await _deliveryLocationService.GetAllDeliveryLocationsAsync();
            return Ok(deliveryLocations);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDeliveryLocation([FromBody] CreateDeliveryLocationDto deliveryLocationDto)
        {
            await _deliveryLocationService.CreateDeliveryLocationAsync(deliveryLocationDto);
            return CreatedAtAction(nameof(GetDeliveryLocationById), new { deliveryLocationId = deliveryLocationDto.Name }, deliveryLocationDto);
        }

        [HttpPut("{deliveryLocationId}")]
        public async Task<IActionResult> UpdateDeliveryLocation(int deliveryLocationId, [FromBody] UpdateDeliveryLocationDto deliveryLocationDto)
        {
            await _deliveryLocationService.UpdateDeliveryLocationAsync(deliveryLocationId, deliveryLocationDto);
            return NoContent();
        }

        [HttpDelete("{deliveryLocationId}")]
        public async Task<IActionResult> DeleteDeliveryLocation(int deliveryLocationId)
        {
            await _deliveryLocationService.DeleteDeliveryLocationAsync(deliveryLocationId);
            return NoContent();
        }
    }
}
