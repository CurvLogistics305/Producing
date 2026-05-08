using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries;

namespace ProducingAPI.Controllers.Entity.Shipments.Deliveries
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveriesController(IDeliveryService deliveryService) : ControllerBase
    {
        private readonly IDeliveryService _deliveryService = deliveryService;

        [HttpGet("{deliveryId}")]
        public async Task<IActionResult> GetDeliveryById(int deliveryId)
        {
            var delivery = await _deliveryService.GetDeliveryByIdAsync(deliveryId);

            if (delivery == null)
                return NotFound();

            return Ok(delivery);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDeliveries()
        {
            var deliveries = await _deliveryService.GetAllDeliveriesAsync();
            return Ok(deliveries);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDelivery([FromBody] CreateDeliveryDto deliveryDto)
        {
            var createdDeliveryId = await _deliveryService.CreateDeliveryAsync(deliveryDto);
            var createdDelivery = await _deliveryService.GetDeliveryByIdAsync(createdDeliveryId);

            return CreatedAtAction(nameof(GetDeliveryById), new { deliveryId = createdDeliveryId }, createdDelivery);
        }

        [HttpPut("{deliveryId}")]
        public async Task<IActionResult> UpdateDelivery(int deliveryId, [FromBody] UpdateDeliveryDto deliveryDto)
        {
            await _deliveryService.UpdateDeliveryAsync(deliveryId, deliveryDto);
            return NoContent();
        }

        [HttpDelete("{deliveryId}")]
        public async Task<IActionResult> DeleteDelivery(int deliveryId)
        {
            await _deliveryService.DeleteDeliveryAsync(deliveryId);
            return NoContent();
        }
    }
}
