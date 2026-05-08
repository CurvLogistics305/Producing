using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentStartDate;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;

namespace ProducingAPI.Controllers.Entity.Shipments.Dates
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentStartDatesController(IShipmentStartDateService shipmentStartDateService) : ControllerBase
    {
        private readonly IShipmentStartDateService _shipmentStartDateService = shipmentStartDateService;

        [HttpGet("{shipmentStartDateId}")]
        public async Task<IActionResult> GetShipmentStartDateById(int shipmentStartDateId)
        {
            var shipmentStartDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(shipmentStartDateId);

            if (shipmentStartDate == null)
                return NotFound();

            return Ok(shipmentStartDate);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShipmentStartDates()
        {
            var shipmentStartDates = await _shipmentStartDateService.GetAllShipmentStartDatesAsync();
            return Ok(shipmentStartDates);
        }

        [HttpPost]
        public async Task<IActionResult> CreateShipmentStartDate([FromBody] CreateShipmentStartDateDto shipmentStartDateDto)
        {
            var createdShipmentStartDateId = await _shipmentStartDateService.CreateShipmentStartDateAsync(shipmentStartDateDto);
            return CreatedAtAction(nameof(GetShipmentStartDateById), new { shipmentStartDateId = createdShipmentStartDateId }, shipmentStartDateDto);
        }

        [HttpPut("{shipmentStartDateId}")]
        public async Task<IActionResult> UpdateShipmentStartDate(int shipmentStartDateId, [FromBody] UpdateShipmentStartDateDto shipmentStartDateDto)
        {
            await _shipmentStartDateService.UpdateShipmentStartDateAsync(shipmentStartDateId, shipmentStartDateDto);
            return NoContent();
        }

        [HttpDelete("{shipmentStartDateId}")]
        public async Task<IActionResult> DeleteShipmentStartDate(int shipmentStartDateId)
        {
            await _shipmentStartDateService.DeleteShipmentStartDateAsync(shipmentStartDateId);
            return NoContent();
        }
    }
}
