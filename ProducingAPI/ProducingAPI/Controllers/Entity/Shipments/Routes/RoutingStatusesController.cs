using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingStatus;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes;

namespace ProducingAPI.Controllers.Entity.Shipments.Routes
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoutingStatusesController : ControllerBase
    {
        private readonly IRoutingStatusService _routingStatusService;

        public RoutingStatusesController(IRoutingStatusService routingStatusService)
        {
            _routingStatusService = routingStatusService;
        }

        [HttpGet("{routingStatusId}")]
        public async Task<IActionResult> GetRoutingStatusById(int routingStatusId)
        {
            var routingStatus = await _routingStatusService.GetRoutingStatusByIdAsync(routingStatusId);

            if (routingStatus == null)
                return NotFound();

            return Ok(routingStatus);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRoutingStatuses()
        {
            var routingStatuses = await _routingStatusService.GetAllRoutingStatusesAsync();
            return Ok(routingStatuses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoutingStatus([FromBody] CreateRoutingStatusDto routingStatusDto)
        {
            var createdRoutingStatusId = await _routingStatusService.CreateRoutingStatusAsync(routingStatusDto);
            return CreatedAtAction(nameof(GetRoutingStatusById), new { routingStatusId = createdRoutingStatusId }, routingStatusDto);
        }

        [HttpPut("{routingStatusId}")]
        public async Task<IActionResult> UpdateRoutingStatus(int routingStatusId, [FromBody] UpdateRoutingStatusDto routingStatusDto)
        {
            await _routingStatusService.UpdateRoutingStatusAsync(routingStatusId, routingStatusDto);
            return NoContent();
        }

        [HttpDelete("{routingStatusId}")]
        public async Task<IActionResult> DeleteRoutingStatus(int routingStatusId)
        {
            await _routingStatusService.DeleteRoutingStatusAsync(routingStatusId);
            return NoContent();
        }
    }
}
