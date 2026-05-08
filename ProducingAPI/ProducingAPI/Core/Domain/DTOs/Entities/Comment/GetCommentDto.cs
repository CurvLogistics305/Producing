namespace ProducingAPI.Core.Domain.DTOs.Entities.Comment
{
    public class GetCommentDto
    {
        public int CommentId { get; set; }
        public string UserId { get; set; }
        public string Message { get; set; }
        public bool IsPrivate { get; set; }
        public DateTime? Posted { get; set; }
        public DateTime? Edited { get; set; }
    }
}
