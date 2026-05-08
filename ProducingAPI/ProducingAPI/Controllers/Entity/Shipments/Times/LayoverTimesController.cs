using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Times.LayoverTime;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Times;

namespace ProducingAPI.Controllers.Entity.Shipments.Times
{
    [ApiController]
    [Route("api/[controller]")]
    public class LayoverTimesController : ControllerBase
    {
        private readonly ILayoverTimeService _layoverTimeService;

        public LayoverTimesController(ILayoverTimeService layoverTimeService)
        {
            _layoverTimeService = layoverTimeService;
        }

        [HttpGet("{layoverTimeId}")]
        public async Task<IActionResult> GetLayoverTimeById(int layoverTimeId)
        {
            var layoverTime = await _layoverTimeService.GetLayoverTimeByIdAsync(layoverTimeId);

            if (layoverTime == null)
                return NotFound();

            return Ok(layoverTime);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLayoverTimes()
        {
            var layoverTimes = await _layoverTimeService.GetAllLayoverTimesAsync();
            return Ok(layoverTimes);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLayoverTime([FromBody] CreateLayoverTimeDto layoverTimeDto)
        {
            var createdLayoverTimeId = await _layoverTimeService.CreateLayoverTimeAsync(layoverTimeDto);
            return CreatedAtAction(nameof(GetLayoverTimeById), new { layoverTimeId = createdLayoverTimeId }, layoverTimeDto);
        }

        [HttpPut("{layoverTimeId}")]
        public async Task<IActionResult> UpdateLayoverTime(int layoverTimeId, [FromBody] UpdateLayoverTimeDto layoverTimeDto)
        {
            await _layoverTimeService.UpdateLayoverTimeAsync(layoverTimeId, layoverTimeDto);
            return NoContent();
        }

        [HttpDelete("{layoverTimeId}")]
        public async Task<IActionResult> DeleteLayoverTime(int layoverTimeId)
        {
            await _layoverTimeService.DeleteLayoverTimeAsync(layoverTimeId);
            return NoContent();
        }
    }
}
