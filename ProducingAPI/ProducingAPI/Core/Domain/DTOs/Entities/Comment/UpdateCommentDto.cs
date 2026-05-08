namespace ProducingAPI.Core.Domain.DTOs.Entities.Comment
{
    public class UpdateCommentDto
    {
        public string Message { get; set; }
        public bool IsPrivate { get; set; }
    }
}
