namespace ProducingAPI.Core.Domain.DTOs.Entities.Comment
{
    public class CreateCommentDto
    {
        public string UserId { get; set; }
        public string Message { get; set; }
        public bool IsPrivate { get; set; }
    }
}
