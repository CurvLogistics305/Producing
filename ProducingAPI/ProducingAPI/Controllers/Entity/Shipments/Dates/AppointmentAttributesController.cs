using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentAttribute;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;

namespace ProducingAPI.Controllers.Entity.Shipments.Dates
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentAttributesController(IAppointmentAttributeService appointmentAttributeService) : ControllerBase
    {
        private readonly IAppointmentAttributeService _appointmentAttributeService = appointmentAttributeService;

        [HttpGet]
        public async Task<IActionResult> GetAllAppointmentAttributes()
        {
            var attributes = await _appointmentAttributeService.GetAllAppointmentAttributesAsync();
            return Ok(attributes);
        }

        [HttpGet("{appointmentAttributeId}")]
        public async Task<IActionResult> GetAppointmentAttributeById(int appointmentAttributeId)
        {
            var appointmentAttribute = await _appointmentAttributeService.GetAppointmentAttributeByIdAsync(appointmentAttributeId);

            if (appointmentAttribute == null)
                return NotFound();

            return Ok(appointmentAttribute);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointmentAttribute([FromBody] CreateAppointmentAttributeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdAppointmentAttributeId = await _appointmentAttributeService.CreateAppointmentAttributeAsync(dto);
            var createdAppointmentAttribute = await _appointmentAttributeService.GetAppointmentAttributeByIdAsync(createdAppointmentAttributeId);

            return CreatedAtAction(nameof(GetAppointmentAttributeById), new { appointmentAttributeId = createdAppointmentAttributeId }, createdAppointmentAttribute);
        }

        [HttpPut("{appointmentAttributeId}")]
        public async Task<IActionResult> UpdateAppointmentAttribute(int appointmentAttributeId, [FromBody] UpdateAppointmentAttributeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _appointmentAttributeService.UpdateAppointmentAttributeAsync(appointmentAttributeId, dto);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }

            return NoContent();
        }

        [HttpDelete("{appointmentAttributeId}")]
        public async Task<IActionResult> DeleteAppointmentAttribute(int appointmentAttributeId)
        {
            try
            {
                await _appointmentAttributeService.DeleteAppointmentAttributeAsync(appointmentAttributeId);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }

            return NoContent();
        }
    }
}