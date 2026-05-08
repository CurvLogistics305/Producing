using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RouteStep;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [ApiController]
    [Route("api/[controller]")]
    public class RouteStepsController : ControllerBase
    {
        private readonly IRouteStepService _routeStepService;

        public RouteStepsController(IRouteStepService routeStepService)
        {
            _routeStepService = routeStepService;
        }

        [HttpGet("{routeStepId}")]
        public async Task<IActionResult> GetRouteStepById(int routeStepId)
        {
            var routeStep = await _routeStepService.GetRouteStepByIdAsync(routeStepId);

            if (routeStep == null)
                return NotFound();

            return Ok(routeStep);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRouteSteps()
        {
            var routeSteps = await _routeStepService.GetAllRouteStepsAsync();
            return Ok(routeSteps);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRouteStep([FromBody] CreateRouteStepDto routeStepDto)
        {
            var createdRouteStepId = await _routeStepService.CreateRouteStepAsync(routeStepDto);
            return CreatedAtAction(nameof(GetRouteStepById), new { routeStepId = createdRouteStepId }, routeStepDto);
        }

        [HttpPut("{routeStepId}")]
        public async Task<IActionResult> UpdateRouteStep(int routeStepId, [FromBody] UpdateRouteStepDto routeStepDto)
        {
            await _routeStepService.UpdateRouteStepAsync(routeStepId, routeStepDto);
            return NoContent();
        }

        [HttpDelete("{routeStepId}")]
        public async Task<IActionResult> DeleteRouteStep(int routeStepId)
        {
            await _routeStepService.DeleteRouteStepAsync(routeStepId);
            return NoContent();
        }
    }
}
