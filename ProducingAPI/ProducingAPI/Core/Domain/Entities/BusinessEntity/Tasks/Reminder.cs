using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks
{
    public class Reminder
    {
        [Key]
        public int ReminderId { get; set; }
        public int Flex { get; set; }
        public string ReminderType { get; set; }
        public DateTime Date { get; set; }
        public bool HasTime { get; set; }
    }
}