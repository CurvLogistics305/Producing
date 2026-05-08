using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.OriginalAppointmentDate;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;

namespace ProducingAPI.Controllers.Entity.Shipments.Dates
{
    [Route("api/[controller]")]
    [ApiController]
    public class OriginalAppointmentDatesController(IOriginalAppointmentDateService originalAppointmentDateService) : ControllerBase
    {
        private readonly IOriginalAppointmentDateService _originalAppointmentDateService = originalAppointmentDateService;

        [HttpGet("{originalAppointmentDateId}")]
        public async Task<IActionResult> GetOriginalAppointmentDateById(int originalAppointmentDateId)
        {
            var originalAppointmentDate = await _originalAppointmentDateService.GetOriginalAppointmentDateByIdAsync(originalAppointmentDateId);

            if (originalAppointmentDate == null)
                return NotFound();

            return Ok(originalAppointmentDate);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOriginalAppointmentDates()
        {
            var originalAppointmentDates = await _originalAppointmentDateService.GetAllOriginalAppointmentDatesAsync();
            return Ok(originalAppointmentDates);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOriginalAppointmentDate([FromBody] CreateOriginalAppointmentDateDto originalAppointmentDateDto)
        {
            await _originalAppointmentDateService.CreateOriginalAppointmentDateAsync(originalAppointmentDateDto);
            return CreatedAtAction(nameof(GetOriginalAppointmentDateById), new { originalAppointmentDateId = originalAppointmentDateDto.SchedulingType }, originalAppointmentDateDto);
        }

        [HttpPut("{originalAppointmentDateId}")]
        public async Task<IActionResult> UpdateOriginalAppointmentDate(int originalAppointmentDateId, [FromBody] UpdateOriginalAppointmentDateDto originalAppointmentDateDto)
        {
            await _originalAppointmentDateService.UpdateOriginalAppointmentDateAsync(originalAppointmentDateId, originalAppointmentDateDto);
            return NoContent();
        }

        [HttpDelete("{originalAppointmentDateId}")]
        public async Task<IActionResult> DeleteOriginalAppointmentDate(int originalAppointmentDateId)
        {
            await _originalAppointmentDateService.DeleteOriginalAppointmentDateAsync(originalAppointmentDateId);
            return NoContent();
        }
    }
}
