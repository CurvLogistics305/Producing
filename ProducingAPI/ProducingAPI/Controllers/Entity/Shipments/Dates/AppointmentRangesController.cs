using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentRange;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;

namespace ProducingAPI.Controllers.Entity.Shipments.Dates
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentRangesController(IAppointmentRangeService appointmentRangeService) : ControllerBase
    {
        private readonly IAppointmentRangeService _appointmentRangeService = appointmentRangeService;

        [HttpGet("{appointmentRangeId}")]
        public async Task<IActionResult> GetAppointmentRangeById(int appointmentRangeId)
        {
            var appointmentRange = await _appointmentRangeService.GetAppointmentRangeByIdAsync(appointmentRangeId);

            if (appointmentRange == null)
                return NotFound();


            return Ok(appointmentRange);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAppointmentRanges()
        {
            var appointmentRanges = await _appointmentRangeService.GetAllAppointmentRangesAsync();
            return Ok(appointmentRanges);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointmentRange([FromBody] CreateAppointmentRangeDto appointmentRangeDto)
        {
            await _appointmentRangeService.CreateAppointmentRangeAsync(appointmentRangeDto);
            return CreatedAtAction(nameof(GetAppointmentRangeById), new { appointmentRangeId = appointmentRangeDto.FromShipmentDateId }, appointmentRangeDto);
        }

        [HttpPut("{appointmentRangeId}")]
        public async Task<IActionResult> UpdateAppointmentRange(int appointmentRangeId, [FromBody] UpdateAppointmentRangeDto appointmentRangeDto)
        {
            await _appointmentRangeService.UpdateAppointmentRangeAsync(appointmentRangeId, appointmentRangeDto);
            return NoContent();
        }

        [HttpDelete("{appointmentRangeId}")]
        public async Task<IActionResult> DeleteAppointmentRange(int appointmentRangeId)
        {
            await _appointmentRangeService.DeleteAppointmentRangeAsync(appointmentRangeId);
            return NoContent();
        }
    }
}
