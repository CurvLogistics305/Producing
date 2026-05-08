using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Detination;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class DestinationsController(IDestinationService destinationService) : ControllerBase
    {
        private readonly IDestinationService _destinationService = destinationService;

        [HttpGet("{destinationId}")]
        public async Task<IActionResult> GetDestinationById(int destinationId)
        {
            var destination = await _destinationService.GetDestinationByIdAsync(destinationId);

            if (destination == null)
                return NotFound();

            return Ok(destination);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDestinations()
        {
            var destinations = await _destinationService.GetAllDestinationsAsync();
            return Ok(destinations);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDestination([FromBody] CreateDestinationDto destinationDto)
        {
            var createdDestinationId = await _destinationService.CreateDestinationAsync(destinationDto);
            return CreatedAtAction(nameof(GetDestinationById), new { destinationId = createdDestinationId }, destinationDto);
        }

        [HttpPut("{destinationId}")]
        public async Task<IActionResult> UpdateDestination(int destinationId, [FromBody] UpdateDestinationDto destinationDto)
        {
            await _destinationService.UpdateDestinationAsync(destinationId, destinationDto);
            return NoContent();
        }

        [HttpDelete("{destinationId}")]
        public async Task<IActionResult> DeleteDestination(int destinationId)
        {
            await _destinationService.DeleteDestinationAsync(destinationId);
            return NoContent();
        }
    }
}
