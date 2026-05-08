namespace ProducingAPI.Core.Domain.DTOs.Entities.Tasks.TaskFollower
{
    public class CreateTaskFollowerDto
    {
        public int TaskId { get; set; }
        public string UserId { get; set; }
    }
}
