using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Asset.MovementStatus;
using ProducingAPI.Core.Services.Entities.Interfaces.Asset;

namespace ProducingAPI.Controllers.Entity.Asset
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovementStatusesController : ControllerBase
    {
        private readonly IMovementStatusService _movementStatusService;

        public MovementStatusesController(IMovementStatusService movementStatusService)
        {
            _movementStatusService = movementStatusService;
        }

        [HttpGet("{movementStatusId}")]
        public async Task<IActionResult> GetMovementStatusById(int movementStatusId)
        {
            try
            {
                var movementStatus = await _movementStatusService.GetMovementStatusByIdAsync(movementStatusId);
                return Ok(movementStatus);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMovementStatuses()
        {
            var movementStatuses = await _movementStatusService.GetAllMovementStatusesAsync();
            return Ok(movementStatuses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMovementStatus([FromBody] CreateMovementStatusDto movementStatusDto)
        {
            if (movementStatusDto == null)
                return BadRequest(new { message = "Invalid data" });

            try
            {
                var createdId = await _movementStatusService.CreateMovementStatusAsync(movementStatusDto);
                return CreatedAtAction(nameof(GetMovementStatusById), new { movementStatusId = createdId }, movementStatusDto);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{movementStatusId}")]
        public async Task<IActionResult> UpdateMovementStatus(int movementStatusId, [FromBody] UpdateMovementStatusDto movementStatusDto)
        {
            if (movementStatusDto == null)
                return BadRequest(new { message = "Invalid data" });

            try
            {
                await _movementStatusService.UpdateMovementStatusAsync(movementStatusId, movementStatusDto);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{movementStatusId}")]
        public async Task<IActionResult> DeleteMovementStatus(int movementStatusId)
        {
            try
            {
                await _movementStatusService.DeleteMovementStatusAsync(movementStatusId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
