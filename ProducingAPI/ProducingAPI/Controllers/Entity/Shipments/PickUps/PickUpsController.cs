using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps;

namespace ProducingAPI.Controllers.Entity.Shipments.PickUps
{
    [ApiController]
    [Route("api/[controller]")]
    public class PickUpsController(IPickUpService pickUpService) : ControllerBase
    {
        private readonly IPickUpService _pickUpService = pickUpService;

        [HttpGet("{pickUpId}")]
        public async Task<IActionResult> GetPickUpById(int pickUpId)
        {
            var pickUp = await _pickUpService.GetPickUpByIdAsync(pickUpId);

            if (pickUp == null)
                return NotFound();

            return Ok(pickUp);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPickUps()
        {
            var pickUps = await _pickUpService.GetAllPickUpsAsync();
            return Ok(pickUps);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePickUp([FromBody] CreatePickUpDto pickUpDto)
        {
            var createdPickUpId = await _pickUpService.CreatePickUpAsync(pickUpDto);
            var createdPickUp = await _pickUpService.GetPickUpByIdAsync(createdPickUpId);

            return CreatedAtAction(nameof(GetPickUpById), new { pickUpId = createdPickUpId }, createdPickUp);
        }

        [HttpPut("{pickUpId}")]
        public async Task<IActionResult> UpdatePickUp(int pickUpId, [FromBody] UpdatePickUpDto pickUpDto)
        {
            await _pickUpService.UpdatePickUpAsync(pickUpId, pickUpDto);
            return NoContent();
        }

        [HttpDelete("{pickUpId}")]
        public async Task<IActionResult> DeletePickUp(int pickUpId)
        {
            await _pickUpService.DeletePickUpAsync(pickUpId);
            return NoContent();
        }
    }
}
