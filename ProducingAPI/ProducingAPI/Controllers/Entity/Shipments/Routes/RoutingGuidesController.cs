using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingGuide;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoutingGuidesController : ControllerBase
    {
        private readonly IRoutingGuideService _routingGuideService;

        public RoutingGuidesController(IRoutingGuideService routingGuideService)
        {
            _routingGuideService = routingGuideService;
        }

        [HttpGet("{routingGuideId}")]
        public async Task<IActionResult> GetRoutingGuideById(int routingGuideId)
        {
            var routingGuide = await _routingGuideService.GetRoutingGuideByIdAsync(routingGuideId);

            if (routingGuide == null)
                return NotFound();

            return Ok(routingGuide);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoutingGuides()
        {
            var routingGuides = await _routingGuideService.GetAllRoutingGuidesAsync();
            return Ok(routingGuides);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoutingGuide([FromBody] CreateRoutingGuideDto routingGuideDto)
        {
            var createdRoutingGuideId = await _routingGuideService.CreateRoutingGuideAsync(routingGuideDto);
            return CreatedAtAction(nameof(GetRoutingGuideById), new { routingGuideId = createdRoutingGuideId }, routingGuideDto);
        }

        [HttpPut("{routingGuideId}")]
        public async Task<IActionResult> UpdateRoutingGuide(int routingGuideId, [FromBody] UpdateRoutingGuideDto routingGuideDto)
        {
            await _routingGuideService.UpdateRoutingGuideAsync(routingGuideId, routingGuideDto);
            return NoContent();
        }

        [HttpDelete("{routingGuideId}")]
        public async Task<IActionResult> DeleteRoutingGuide(int routingGuideId)
        {
            await _routingGuideService.DeleteRoutingGuideAsync(routingGuideId);
            return NoContent();
        }
    }
}
