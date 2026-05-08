using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingSequence;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoutingSequencesController : ControllerBase
    {
        private readonly IRoutingSequenceService _routingSequenceService;

        public RoutingSequencesController(IRoutingSequenceService routingSequenceService)
        {
            _routingSequenceService = routingSequenceService;
        }

        [HttpGet("{routingSequenceId}")]
        public async Task<IActionResult> GetRoutingSequenceById(int routingSequenceId)
        {
            var routingSequence = await _routingSequenceService.GetRoutingSequenceByIdAsync(routingSequenceId);

            if (routingSequence == null)
                return NotFound();

            return Ok(routingSequence);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoutingSequences()
        {
            var routingSequences = await _routingSequenceService.GetAllRoutingSequencesAsync();
            return Ok(routingSequences);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoutingSequence([FromBody] CreateRoutingSequenceDto routingSequenceDto)
        {
            var createdRoutingSequenceId = await _routingSequenceService.CreateRoutingSequenceAsync(routingSequenceDto);
            return CreatedAtAction(nameof(GetRoutingSequenceById), new { routingSequenceId = createdRoutingSequenceId }, routingSequenceDto);
        }

        [HttpPut("{routingSequenceId}")]
        public async Task<IActionResult> UpdateRoutingSequence(int routingSequenceId, [FromBody] UpdateRoutingSequenceDto routingSequenceDto)
        {
            await _routingSequenceService.UpdateRoutingSequenceAsync(routingSequenceId, routingSequenceDto);
            return NoContent();
        }

        [HttpDelete("{routingSequenceId}")]
        public async Task<IActionResult> DeleteRoutingSequence(int routingSequenceId)
        {
            await _routingSequenceService.DeleteRoutingSequenceAsync(routingSequenceId);
            return NoContent();
        }
    }
}
