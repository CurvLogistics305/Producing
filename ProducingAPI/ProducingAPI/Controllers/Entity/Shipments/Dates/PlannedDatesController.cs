using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.PlannedDate;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;

namespace ProducingAPI.Controllers.Entity.Shipments.Dates
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlannedDatesController(IPlannedDateService plannedDateService) : ControllerBase
    {
        private readonly IPlannedDateService _plannedDateService = plannedDateService;

        [HttpGet("{plannedDateId}")]
        public async Task<IActionResult> GetPlannedDateById(int plannedDateId)
        {
            var plannedDate = await _plannedDateService.GetPlannedDateByIdAsync(plannedDateId);

            if (plannedDate == null)
                return NotFound();

            return Ok(plannedDate);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPlannedDates()
        {
            var plannedDates = await _plannedDateService.GetAllPlannedDatesAsync();
            return Ok(plannedDates);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePlannedDate([FromBody] CreatePlannedDateDto plannedDateDto)
        {
            await _plannedDateService.CreatePlannedDateAsync(plannedDateDto);
            return CreatedAtAction(nameof(GetPlannedDateById), new { plannedDateId = plannedDateDto.SchedulingType }, plannedDateDto);
        }

        [HttpPut("{plannedDateId}")]
        public async Task<IActionResult> UpdatePlannedDate(int plannedDateId, [FromBody] UpdatePlannedDateDto plannedDateDto)
        {
            await _plannedDateService.UpdatePlannedDateAsync(plannedDateId, plannedDateDto);
            return NoContent();
        }

        [HttpDelete("{plannedDateId}")]
        public async Task<IActionResult> DeletePlannedDate(int plannedDateId)
        {
            await _plannedDateService.DeletePlannedDateAsync(plannedDateId);
            return NoContent();
        }
    }
}
