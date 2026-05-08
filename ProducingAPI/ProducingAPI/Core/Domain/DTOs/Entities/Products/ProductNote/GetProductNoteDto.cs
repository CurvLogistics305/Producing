namespace ProducingAPI.Core.Domain.DTOs.Product_.ProductNote
{
    public class GetProductNoteDto
    {
        public int ProductId { get; set; }
        public int NoteId { get; set; }
        public string ProductName { get; set; }
        public string NoteContent { get; set; }
    }
}
