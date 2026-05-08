using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.RunningLate;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [ApiController]
    [Route("api/[controller]")]
    public class RunningLatesController : ControllerBase
    {
        private readonly IRunningLateService _runningLateService;

        public RunningLatesController(IRunningLateService runningLateService)
        {
            _runningLateService = runningLateService;
        }

        [HttpGet("{runningLateId}")]
        public async Task<IActionResult> GetRunningLateById(int runningLateId)
        {
            var runningLate = await _runningLateService.GetRunningLateByIdAsync(runningLateId);

            if (runningLate == null)
                return NotFound();

            return Ok(runningLate);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRunningLates()
        {
            var runningLates = await _runningLateService.GetAllRunningLatesAsync();
            return Ok(runningLates);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRunningLate([FromBody] CreateRunningLateDto runningLateDto)
        {
            var createdRunningLateId = await _runningLateService.CreateRunningLateAsync(runningLateDto);
            return CreatedAtAction(nameof(GetRunningLateById), new { runningLateId = createdRunningLateId }, runningLateDto);
        }

        [HttpPut("{runningLateId}")]
        public async Task<IActionResult> UpdateRunningLate(int runningLateId, [FromBody] UpdateRunningLateDto runningLateDto)
        {
            await _runningLateService.UpdateRunningLateAsync(runningLateId, runningLateDto);
            return NoContent();
        }

        [HttpDelete("{runningLateId}")]
        public async Task<IActionResult> DeleteRunningLate(int runningLateId)
        {
            await _runningLateService.DeleteRunningLateAsync(runningLateId);
            return NoContent();
        }
    }
}
