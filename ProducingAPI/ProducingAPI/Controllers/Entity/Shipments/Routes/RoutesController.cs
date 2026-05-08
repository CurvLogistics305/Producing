using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoutesController : ControllerBase
    {
        private readonly IRouteService _routeService;

        public RoutesController(IRouteService routeService)
        {
            _routeService = routeService;
        }

        [HttpGet("{routeId}")]
        public async Task<IActionResult> GetRouteById(int routeId)
        {
            var route = await _routeService.GetRouteByIdAsync(routeId);

            if (route == null)
                return NotFound();

            return Ok(route);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoutes()
        {
            var routes = await _routeService.GetAllRoutesAsync();
            return Ok(routes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoute([FromBody] CreateRouteDto routeDto)
        {
            var createdRouteId = await _routeService.CreateRouteAsync(routeDto);
            return CreatedAtAction(nameof(GetRouteById), new { routeId = createdRouteId }, routeDto);
        }

        [HttpPut("{routeId}")]
        public async Task<IActionResult> UpdateRoute(int routeId, [FromBody] UpdateRouteDto routeDto)
        {
            await _routeService.UpdateRouteAsync(routeId, routeDto);
            return NoContent();
        }

        [HttpDelete("{routeId}")]
        public async Task<IActionResult> DeleteRoute(int routeId)
        {
            await _routeService.DeleteRouteAsync(routeId);
            return NoContent();
        }
    }
}
