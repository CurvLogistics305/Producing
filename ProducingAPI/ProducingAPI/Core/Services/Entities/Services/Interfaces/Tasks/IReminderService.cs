using ProducingAPI.Core.Domain.DTOs.Entities.Tasks.Reminder;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Tasks
{
    public interface IReminderService
    {
        Task<List<GetReminderDto>> GetAllRemindersAsync();
        Task<GetReminderDto> GetReminderByIdAsync(int reminderId);
        Task<int> CreateReminderAsync(CreateReminderDto reminderDto);
        Task UpdateReminderAsync(int reminderId, UpdateReminderDto reminderDto);
        Task DeleteReminderAsync(int reminderId);
    }
}
