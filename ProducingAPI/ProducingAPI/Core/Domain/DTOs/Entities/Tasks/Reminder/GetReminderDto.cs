namespace ProducingAPI.Core.Domain.DTOs.Entities.Tasks.Reminder
{
    public class GetReminderDto
    {
        public int ReminderId { get; set; }
        public int Flex { get; set; }
        public string ReminderType { get; set; }
        public DateTime Date { get; set; }
        public bool HasTime { get; set; }
    }
}
