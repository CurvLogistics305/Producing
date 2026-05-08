namespace ProducingAPI.Core.Domain.DTOs.Entities.Tasks
{
    public class GetTaskDto
    {
        public int TaskId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Completed { get; set; }
        public bool Overdue { get; set; }
        public DateTime DueDate { get; set; }
        public string CreatedById { get; set; }
        public string AssigneeId { get; set; }
    }
}
