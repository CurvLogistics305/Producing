namespace ProducingAPI.Core.Domain.DTOs.Entities.Tasks.Reminder
{
    public class UpdateReminderDto
    {
        public int Flex { get; set; }
        public string ReminderType { get; set; }
        public DateTime Date { get; set; }
        public bool HasTime { get; set; }
    }
}
