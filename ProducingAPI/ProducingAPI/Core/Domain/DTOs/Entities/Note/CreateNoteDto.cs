namespace ProducingAPI.Core.Domain.DTOs.Entities.Note
{
    public class CreateNoteDto
    {
        public string Content { get; set; } = string.Empty;
        public string CreatedById { get; set; } = string.Empty;
        public int OrderId { get; set; }
    }
}
