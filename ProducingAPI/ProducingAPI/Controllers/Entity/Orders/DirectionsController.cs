using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.Direction;
using ProducingAPI.Core.Services.Entities.Interfaces.Orders;

namespace ProducingAPI.Controllers.Entity.Orders
{
    [Route("api/[controller]")]
    [ApiController]
    public class DirectionsController(IDirectionService directionService) : ControllerBase
    {
        private readonly IDirectionService _directionService = directionService;

        [HttpGet("{directionId}")]
        public async Task<IActionResult> GetDirectionById(int directionId)
        {
            var direction = await _directionService.GetDirectionByIdAsync(directionId);

            if (direction == null)
                return NotFound();

            return Ok(direction);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDirections()
        {
            var directions = await _directionService.GetAllDirectionsAsync();
            return Ok(directions);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDirection([FromBody] CreateDirectionDto directionDto)
        {
            var createdDirectionId = await _directionService.CreateDirectionAsync(directionDto);

            var createdDirection = await _directionService.GetDirectionByIdAsync(createdDirectionId);

            return CreatedAtAction(nameof(GetDirectionById), new { directionId = createdDirectionId }, createdDirection);
        }

        [HttpPut("{directionId}")]
        public async Task<IActionResult> UpdateDirection(int directionId, [FromBody] UpdateDirectionDto directionDto)
        {
            await _directionService.UpdateDirectionAsync(directionId, directionDto);
            return NoContent();
        }

        [HttpDelete("{directionId}")]
        public async Task<IActionResult> DeleteDirection(int directionId)
        {
            await _directionService.DeleteDirectionAsync(directionId);
            return NoContent();
        }
    }
}
