using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Tasks.Reminder;
using ProducingAPI.Core.Services.Entities.Interfaces.Tasks;

namespace ProducingAPI.Controllers.Entity.Tasks
{
    [Route("api/[controller]")]
    [ApiController]
    public class RemindersController : ControllerBase
    {
        private readonly IReminderService _reminderService;

        public RemindersController(IReminderService reminderService)
        {
            _reminderService = reminderService;
        }

        [HttpGet("{reminderId}")]
        public async Task<IActionResult> GetReminderById(int reminderId)
        {
            var reminder = await _reminderService.GetReminderByIdAsync(reminderId);

            if (reminder == null)
                return NotFound();

            return Ok(reminder);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllReminders()
        {
            var reminders = await _reminderService.GetAllRemindersAsync();
            return Ok(reminders);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReminder([FromBody] CreateReminderDto reminderDto)
        {
            var createdReminderId = await _reminderService.CreateReminderAsync(reminderDto);
            return CreatedAtAction(nameof(GetReminderById), new { reminderId = createdReminderId }, reminderDto);
        }

        [HttpPut("{reminderId}")]
        public async Task<IActionResult> UpdateReminder(int reminderId, [FromBody] UpdateReminderDto reminderDto)
        {
            await _reminderService.UpdateReminderAsync(reminderId, reminderDto);
            return NoContent();
        }

        [HttpDelete("{reminderId}")]
        public async Task<IActionResult> DeleteReminder(int reminderId)
        {
            await _reminderService.DeleteReminderAsync(reminderId);
            return NoContent();
        }
    }
}
