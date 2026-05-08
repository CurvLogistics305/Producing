using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps.PickUpDates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps;

namespace ProducingAPI.Controllers.Entity.Shipments.PickUps
{
    [Route("api/[controller]")]
    [ApiController]
    public class PickUpDatesController : ControllerBase
    {
        private readonly IPickUpDateService _pickUpDateService;

        public PickUpDatesController(IPickUpDateService pickUpDateService)
        {
            _pickUpDateService = pickUpDateService;
        }

        [HttpGet("{pickUpDateId}")]
        public async Task<IActionResult> GetPickUpDateById(int pickUpDateId)
        {
            var pickUpDate = await _pickUpDateService.GetPickUpDateByIdAsync(pickUpDateId);

            if (pickUpDate == null)
                return NotFound();

            return Ok(pickUpDate);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPickUpDates()
        {
            var pickUpDates = await _pickUpDateService.GetAllPickUpDatesAsync();
            return Ok(pickUpDates);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePickUpDate([FromBody] CreatePickUpDateDto pickUpDateDto)
        {
            var createdPickUpDateId = await _pickUpDateService.CreatePickUpDateAsync(pickUpDateDto);
            return CreatedAtAction(nameof(GetPickUpDateById), new { pickUpDateId = createdPickUpDateId }, pickUpDateDto);
        }

        [HttpPut("{pickUpDateId}")]
        public async Task<IActionResult> UpdatePickUpDate(int pickUpDateId, [FromBody] UpdatePickUpDateDto pickUpDateDto)
        {
            await _pickUpDateService.UpdatePickUpDateAsync(pickUpDateId, pickUpDateDto);
            return NoContent();
        }

        [HttpDelete("{pickUpDateId}")]
        public async Task<IActionResult> DeletePickUpDate(int pickUpDateId)
        {
            await _pickUpDateService.DeletePickUpDateAsync(pickUpDateId);
            return NoContent();
        }
    }
}
