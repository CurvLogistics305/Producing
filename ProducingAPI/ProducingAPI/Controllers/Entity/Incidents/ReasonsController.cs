using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Incidents.Reason;
using ProducingAPI.Core.Services.Entities.Interfaces.Incidents;

namespace ProducingAPI.Controllers.Entity.Incidents
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReasonsController : ControllerBase
    {
        private readonly IReasonService _reasonService;

        public ReasonsController(IReasonService reasonService)
        {
            _reasonService = reasonService;
        }

        [HttpGet("{reasonId}")]
        public async Task<IActionResult> GetReasonById(int reasonId)
        {
            var reason = await _reasonService.GetReasonByIdAsync(reasonId);

            if (reason == null)
                return NotFound();

            return Ok(reason);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReasons()
        {
            var reasons = await _reasonService.GetAllReasonsAsync();
            return Ok(reasons);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReason([FromBody] CreateReasonDto reasonDto)
        {
            var createdReasonId = await _reasonService.CreateReasonAsync(reasonDto);
            return CreatedAtAction(nameof(GetReasonById), new { reasonId = createdReasonId }, reasonDto);
        }

        [HttpPut("{reasonId}")]
        public async Task<IActionResult> UpdateReason(int reasonId, [FromBody] UpdateReasonDto reasonDto)
        {
            await _reasonService.UpdateReasonAsync(reasonId, reasonDto);
            return NoContent();
        }

        [HttpDelete("{reasonId}")]
        public async Task<IActionResult> DeleteReason(int reasonId)
        {
            await _reasonService.DeleteReasonAsync(reasonId);
            return NoContent();
        }
    }
}
