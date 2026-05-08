using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentService;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;

namespace ProducingAPI.Controllers.Entity.Shipments.Dates
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentServicesController(IAppointmentServiceService appointmentServiceService) : ControllerBase
    {
        private readonly IAppointmentServiceService _appointmentServiceService = appointmentServiceService;

        [HttpGet("{appointmentServiceId}")]
        public async Task<IActionResult> GetAppointmentServiceById(int appointmentServiceId)
        {
            var appointmentService = await _appointmentServiceService.GetAppointmentServiceByIdAsync(appointmentServiceId);

            if (appointmentService == null)
                return NotFound();

            return Ok(appointmentService);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAppointmentServices()
        {
            var appointmentServices = await _appointmentServiceService.GetAllAppointmentServicesAsync();
            return Ok(appointmentServices);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointmentService([FromBody] CreateAppointmentServiceDto appointmentServiceDto)
        {
            await _appointmentServiceService.CreateAppointmentServiceAsync(appointmentServiceDto);
            return CreatedAtAction(nameof(GetAppointmentServiceById), new { appointmentServiceId = appointmentServiceDto.Key }, appointmentServiceDto);
        }

        [HttpPut("{appointmentServiceId}")]
        public async Task<IActionResult> UpdateAppointmentService(int appointmentServiceId, [FromBody] UpdateAppointmentServiceDto appointmentServiceDto)
        {
            await _appointmentServiceService.UpdateAppointmentServiceAsync(appointmentServiceId, appointmentServiceDto);
            return NoContent();
        }

        [HttpDelete("{appointmentServiceId}")]
        public async Task<IActionResult> DeleteAppointmentService(int appointmentServiceId)
        {
            await _appointmentServiceService.DeleteAppointmentServiceAsync(appointmentServiceId);
            return NoContent();
        }
    }
}
