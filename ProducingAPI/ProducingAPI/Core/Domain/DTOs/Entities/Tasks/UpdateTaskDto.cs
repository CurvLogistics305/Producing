namespace ProducingAPI.Core.Domain.DTOs.Entities.Tasks
{
    public class UpdateTaskDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Completed { get; set; }
        public bool Overdue { get; set; }
        public DateTime DueDate { get; set; }
        public string AssigneeId { get; set; }
    }
}
