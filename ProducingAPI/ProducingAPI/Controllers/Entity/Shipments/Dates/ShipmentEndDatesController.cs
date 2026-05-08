using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentEndDate;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;

namespace ProducingAPI.Controllers.Entity.Shipments.Dates
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentEndDatesController(IShipmentEndDateService shipmentEndDateService) : ControllerBase
    {
        private readonly IShipmentEndDateService _shipmentEndDateService = shipmentEndDateService;

        [HttpGet("{shipmentEndDateId}")]
        public async Task<IActionResult> GetShipmentEndDateById(int shipmentEndDateId)
        {
            var shipmentEndDate = await _shipmentEndDateService.GetShipmentEndDateByIdAsync(shipmentEndDateId);

            if (shipmentEndDate == null)
                return NotFound();

            return Ok(shipmentEndDate);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShipmentEndDates()
        {
            var shipmentEndDates = await _shipmentEndDateService.GetAllShipmentEndDatesAsync();
            return Ok(shipmentEndDates);
        }

        [HttpPost]
        public async Task<IActionResult> CreateShipmentEndDate([FromBody] CreateShipmentEndDateDto shipmentEndDateDto)
        {
            await _shipmentEndDateService.CreateShipmentEndDateAsync(shipmentEndDateDto);
            return CreatedAtAction(nameof(GetShipmentEndDateById), new { shipmentEndDateId = shipmentEndDateDto.Flex }, shipmentEndDateDto);
        }

        [HttpPut("{shipmentEndDateId}")]
        public async Task<IActionResult> UpdateShipmentEndDate(int shipmentEndDateId, [FromBody] UpdateShipmentEndDateDto shipmentEndDateDto)
        {
            await _shipmentEndDateService.UpdateShipmentEndDateAsync(shipmentEndDateId, shipmentEndDateDto);
            return NoContent();
        }

        [HttpDelete("{shipmentEndDateId}")]
        public async Task<IActionResult> DeleteShipmentEndDate(int shipmentEndDateId)
        {
            await _shipmentEndDateService.DeleteShipmentEndDateAsync(shipmentEndDateId);
            return NoContent();
        }
    }
}
