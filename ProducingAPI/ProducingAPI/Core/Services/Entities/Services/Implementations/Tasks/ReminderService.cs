using ProducingAPI.Core.Domain.DTOs.Entities.Tasks.Reminder;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks;
using ProducingAPI.Core.Services.Entities.Interfaces.Tasks;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Tasks;

namespace ProducingAPI.Core.Services.Entities.Implementations.Tasks
{
    public class ReminderService(IReminderRepository reminderRepository) : IReminderService
    {
        private readonly IReminderRepository _reminderRepository = reminderRepository;

        public async Task<GetReminderDto> GetReminderByIdAsync(int reminderId)
        {
            var reminder = await _reminderRepository.GetByIdAsync(reminderId) ??
                throw new Exception("Reminder not found");

            return new GetReminderDto
            {
                ReminderId = reminder.ReminderId,
                Flex = reminder.Flex,
                ReminderType = reminder.ReminderType,
                Date = reminder.Date,
                HasTime = reminder.HasTime
            };
        }

        public async Task<List<GetReminderDto>> GetAllRemindersAsync()
        {
            var reminders = await _reminderRepository.GetAllAsync();

            return reminders.Select(r => new GetReminderDto
            {
                ReminderId = r.ReminderId,
                Flex = r.Flex,
                ReminderType = r.ReminderType,
                Date = r.Date,
                HasTime = r.HasTime
            }).ToList();
        }

        public async Task<int> CreateReminderAsync(CreateReminderDto reminderDto)
        {
            var reminder = new Reminder
            {
                Flex = reminderDto.Flex,
                ReminderType = reminderDto.ReminderType,
                Date = reminderDto.Date,
                HasTime = reminderDto.HasTime
            };

            await _reminderRepository.AddAsync(reminder);

            return reminder.ReminderId;
        }

        public async System.Threading.Tasks.Task UpdateReminderAsync(int reminderId, UpdateReminderDto reminderDto)
        {
            var reminder = await _reminderRepository.GetByIdAsync(reminderId) ??
                throw new Exception("Reminder not found");

            reminder.Flex = reminderDto.Flex;
            reminder.ReminderType = reminderDto.ReminderType;
            reminder.Date = reminderDto.Date;
            reminder.HasTime = reminderDto.HasTime;

            await _reminderRepository.UpdateAsync(reminder);
        }

        public async System.Threading.Tasks.Task DeleteReminderAsync(int reminderId)
        {
            await _reminderRepository.DeleteAsync(reminderId);
        }
    }
}
