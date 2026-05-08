using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Transportation;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransportationsController(ITransportationService transportationService) : ControllerBase
    {
        private readonly ITransportationService _transportationService = transportationService;

        [HttpGet("{transportationId}")]
        public async Task<IActionResult> GetTransportationById(int transportationId)
        {
            var transportation = await _transportationService.GetTransportationByIdAsync(transportationId);

            if (transportation == null)
                return NotFound();

            return Ok(transportation);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTransportations()
        {
            var transportations = await _transportationService.GetAllTransportationsAsync();
            return Ok(transportations);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransportation([FromBody] CreateTransportationDto transportationDto)
        {
            var createdTransportationId = await _transportationService.CreateTransportationAsync(transportationDto);
            return CreatedAtAction(nameof(GetTransportationById), new { transportationId = createdTransportationId }, transportationDto);
        }

        [HttpPut("{transportationId}")]
        public async Task<IActionResult> UpdateTransportation(int transportationId, [FromBody] UpdateTransportationDto transportationDto)
        {
            await _transportationService.UpdateTransportationAsync(transportationId, transportationDto);
            return NoContent();
        }

        [HttpDelete("{transportationId}")]
        public async Task<IActionResult> DeleteTransportation(int transportationId)
        {
            await _transportationService.DeleteTransportationAsync(transportationId);
            return NoContent();
        }
    }
}
