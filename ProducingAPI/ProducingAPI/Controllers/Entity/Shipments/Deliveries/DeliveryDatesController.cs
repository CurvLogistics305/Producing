using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries.DeliveryDates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries;

namespace ProducingAPI.Controllers.Entity.Shipments.Deliveries
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryDatesController(IDeliveryDateService deliveryDateService) : ControllerBase
    {
        private readonly IDeliveryDateService _deliveryDateService = deliveryDateService;

        [HttpGet("{deliveryDateId}")]
        public async Task<IActionResult> GetDeliveryDateById(int deliveryDateId)
        {
            var deliveryDate = await _deliveryDateService.GetDeliveryDateByIdAsync(deliveryDateId);

            if (deliveryDate == null)
                return NotFound();

            return Ok(deliveryDate);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDeliveryDates()
        {
            var deliveryDates = await _deliveryDateService.GetAllDeliveryDatesAsync();
            return Ok(deliveryDates);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDeliveryDate([FromBody] CreateDeliveryDateDto deliveryDateDto)
        {
            await _deliveryDateService.CreateDeliveryDateAsync(deliveryDateDto);
            return CreatedAtAction(nameof(GetDeliveryDateById), new { deliveryDateId = deliveryDateDto.Date }, deliveryDateDto);
        }

        [HttpPut("{deliveryDateId}")]
        public async Task<IActionResult> UpdateDeliveryDate(int deliveryDateId, [FromBody] UpdateDeliveryDateDto deliveryDateDto)
        {
            await _deliveryDateService.UpdateDeliveryDateAsync(deliveryDateId, deliveryDateDto);
            return NoContent();
        }

        [HttpDelete("{deliveryDateId}")]
        public async Task<IActionResult> DeleteDeliveryDate(int deliveryDateId)
        {
            await _deliveryDateService.DeleteDeliveryDateAsync(deliveryDateId);
            return NoContent();
        }
    }
}
