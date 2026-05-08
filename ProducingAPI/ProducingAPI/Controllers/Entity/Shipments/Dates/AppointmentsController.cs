using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.Appointments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;

namespace ProducingAPI.Controllers.Entity.Shipments.Dates
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
    {
        private readonly IAppointmentService _appointmentService = appointmentService;

        [HttpGet("{appointmentId}")]
        public async Task<IActionResult> GetAppointmentById(int appointmentId)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(appointmentId);

            if (appointment == null)
                return NotFound();

            return Ok(appointment);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await _appointmentService.GetAllAppointmentsAsync();
            return Ok(appointments);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto appointmentDto)
        {
            var createdAppointmentId = await _appointmentService.CreateAppointmentAsync(appointmentDto);
            var createdAppointment = await _appointmentService.GetAppointmentByIdAsync(createdAppointmentId);

            return CreatedAtAction(nameof(GetAppointmentById), new { appointmentId = createdAppointmentId }, createdAppointment);
        }

        [HttpPut("{appointmentId}")]
        public async Task<IActionResult> UpdateAppointment(int appointmentId, [FromBody] UpdateAppointmentDto appointmentDto)
        {
            await _appointmentService.UpdateAppointmentAsync(appointmentId, appointmentDto);
            return NoContent();
        }

        [HttpDelete("{appointmentId}")]
        public async Task<IActionResult> DeleteAppointment(int appointmentId)
        {
            await _appointmentService.DeleteAppointmentAsync(appointmentId);
            return NoContent();
        }
    }
}
