using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.LastFreeDay;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;

namespace ProducingAPI.Controllers.Entity.Shipments
{
    [Route("api/[controller]")]
    [ApiController]
    public class LastFreeDaysController(ILastFreeDayService lastFreeDayService) : ControllerBase
    {
        private readonly ILastFreeDayService _lastFreeDayService = lastFreeDayService;

        [HttpGet("{lastFreeDayId}")]
        public async Task<IActionResult> GetLastFreeDayById(int lastFreeDayId)
        {
            var lastFreeDay = await _lastFreeDayService.GetLastFreeDayByIdAsync(lastFreeDayId);

            if (lastFreeDay == null)
                return NotFound();

            return Ok(lastFreeDay);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLastFreeDays()
        {
            var lastFreeDays = await _lastFreeDayService.GetAllLastFreeDaysAsync();
            return Ok(lastFreeDays);
        }

        [HttpPost]
        public async Task<IActionResult> CreateLastFreeDay([FromBody] CreateLastFreeDayDto lastFreeDayDto)
        {
            var createdLastFreeDayId = await _lastFreeDayService.CreateLastFreeDayAsync(lastFreeDayDto);
            return CreatedAtAction(nameof(GetLastFreeDayById), new { lastFreeDayId = createdLastFreeDayId }, lastFreeDayDto);
        }

        [HttpPut("{lastFreeDayId}")]
        public async Task<IActionResult> UpdateLastFreeDay(int lastFreeDayId, [FromBody] UpdateLastFreeDayDto lastFreeDayDto)
        {
            await _lastFreeDayService.UpdateLastFreeDayAsync(lastFreeDayId, lastFreeDayDto);
            return NoContent();
        }

        [HttpDelete("{lastFreeDayId}")]
        public async Task<IActionResult> DeleteLastFreeDay(int lastFreeDayId)
        {
            await _lastFreeDayService.DeleteLastFreeDayAsync(lastFreeDayId);
            return NoContent();
        }
    }
}
