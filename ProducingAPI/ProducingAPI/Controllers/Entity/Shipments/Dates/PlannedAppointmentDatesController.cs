using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.PlannedAppointmentDate;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;

namespace ProducingAPI.Controllers.Entity.Shipments.Dates
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlannedAppointmentDatesController(IPlannedAppointmentDateService plannedAppointmentDateService) : ControllerBase
    {
        private readonly IPlannedAppointmentDateService _plannedAppointmentDateService = plannedAppointmentDateService;

        [HttpGet("{plannedAppointmentDateId}")]
        public async Task<IActionResult> GetPlannedAppointmentDateById(int plannedAppointmentDateId)
        {
            var plannedAppointmentDate = await _plannedAppointmentDateService.GetPlannedAppointmentDateByIdAsync(plannedAppointmentDateId);

            if (plannedAppointmentDate == null)
                return NotFound();

            return Ok(plannedAppointmentDate);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPlannedAppointmentDates()
        {
            var plannedAppointmentDates = await _plannedAppointmentDateService.GetAllPlannedAppointmentDatesAsync();
            return Ok(plannedAppointmentDates);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePlannedAppointmentDate([FromBody] CreatePlannedAppointmentDateDto plannedAppointmentDateDto)
        {
            await _plannedAppointmentDateService.CreatePlannedAppointmentDateAsync(plannedAppointmentDateDto);
            return CreatedAtAction(nameof(GetPlannedAppointmentDateById), new { plannedAppointmentDateId = plannedAppointmentDateDto.SchedulingType }, plannedAppointmentDateDto);
        }

        [HttpPut("{plannedAppointmentDateId}")]
        public async Task<IActionResult> UpdatePlannedAppointmentDate(int plannedAppointmentDateId, [FromBody] UpdatePlannedAppointmentDateDto plannedAppointmentDateDto)
        {
            await _plannedAppointmentDateService.UpdatePlannedAppointmentDateAsync(plannedAppointmentDateId, plannedAppointmentDateDto);
            return NoContent();
        }

        [HttpDelete("{plannedAppointmentDateId}")]
        public async Task<IActionResult> DeletePlannedAppointmentDate(int plannedAppointmentDateId)
        {
            await _plannedAppointmentDateService.DeletePlannedAppointmentDateAsync(plannedAppointmentDateId);
            return NoContent();
        }
    }
}
