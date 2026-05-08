using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.GlobalRoute;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [ApiController]
    [Route("api/[controller]")]
    public class GlobalRoutesController(IGlobalRouteService globalRouteService) : ControllerBase
    {
        private readonly IGlobalRouteService _globalRouteService = globalRouteService;

        [HttpGet("{globalRouteId}")]
        public async Task<IActionResult> GetGlobalRouteById(int globalRouteId)
        {
            var globalRoute = await _globalRouteService.GetGlobalRouteByIdAsync(globalRouteId);

            if (globalRoute == null)
                return NotFound();

            return Ok(globalRoute);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllGlobalRoutes()
        {
            var globalRoutes = await _globalRouteService.GetAllGlobalRoutesAsync();
            return Ok(globalRoutes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateGlobalRoute([FromBody] CreateGlobalRouteDto globalRouteDto)
        {
            var createdGlobalRouteId = await _globalRouteService.CreateGlobalRouteAsync(globalRouteDto);
            return CreatedAtAction(nameof(GetGlobalRouteById), new { globalRouteId = createdGlobalRouteId }, globalRouteDto);
        }

        [HttpPut("{globalRouteId}")]
        public async Task<IActionResult> UpdateGlobalRoute(int globalRouteId, [FromBody] UpdateGlobalRouteDto globalRouteDto)
        {
            await _globalRouteService.UpdateGlobalRouteAsync(globalRouteId, globalRouteDto);
            return NoContent();
        }

        [HttpDelete("{globalRouteId}")]
        public async Task<IActionResult> DeleteGlobalRoute(int globalRouteId)
        {
            await _globalRouteService.DeleteGlobalRouteAsync(globalRouteId);
            return NoContent();
        }
    }
}
