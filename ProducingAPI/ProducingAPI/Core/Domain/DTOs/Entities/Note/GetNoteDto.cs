using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Note
{
    public class GetNoteDto : BaseEntityDto
    {
        public int NoteId { get; set; }
        public string Content { get; set; } = string.Empty;
        public int OrderId { get; set; }
    }
}
