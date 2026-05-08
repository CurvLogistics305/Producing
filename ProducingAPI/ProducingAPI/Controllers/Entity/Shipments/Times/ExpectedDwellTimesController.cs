using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Times.ExpectedDwellTime;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Times;

namespace ProducingAPI.Controllers.Entity.Shipments.Times
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExpectedDwellTimesController : ControllerBase
    {
        private readonly IExpectedDwellTimeService _expectedDwellTimeService;

        public ExpectedDwellTimesController(IExpectedDwellTimeService expectedDwellTimeService)
        {
            _expectedDwellTimeService = expectedDwellTimeService;
        }

        [HttpGet("{expectedDwellTimeId}")]
        public async Task<IActionResult> GetExpectedDwellTimeById(int expectedDwellTimeId)
        {
            var expectedDwellTime = await _expectedDwellTimeService.GetExpectedDwellTimeByIdAsync(expectedDwellTimeId);

            if (expectedDwellTime == null)
                return NotFound();

            return Ok(expectedDwellTime);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllExpectedDwellTimes()
        {
            var expectedDwellTimes = await _expectedDwellTimeService.GetAllExpectedDwellTimesAsync();
            return Ok(expectedDwellTimes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateExpectedDwellTime([FromBody] CreateExpectedDwellTimeDto expectedDwellTimeDto)
        {
            var createdExpectedDwellTimeId = await _expectedDwellTimeService.CreateExpectedDwellTimeAsync(expectedDwellTimeDto);
            return CreatedAtAction(nameof(GetExpectedDwellTimeById), new { expectedDwellTimeId = createdExpectedDwellTimeId }, expectedDwellTimeDto);
        }

        [HttpPut("{expectedDwellTimeId}")]
        public async Task<IActionResult> UpdateExpectedDwellTime(int expectedDwellTimeId, [FromBody] UpdateExpectedDwellTimeDto expectedDwellTimeDto)
        {
            await _expectedDwellTimeService.UpdateExpectedDwellTimeAsync(expectedDwellTimeId, expectedDwellTimeDto);
            return NoContent();
        }

        [HttpDelete("{expectedDwellTimeId}")]
        public async Task<IActionResult> DeleteExpectedDwellTime(int expectedDwellTimeId)
        {
            await _expectedDwellTimeService.DeleteExpectedDwellTimeAsync(expectedDwellTimeId);
            return NoContent();
        }
    }
}
