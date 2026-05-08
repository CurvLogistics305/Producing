using ProducingAPI.Core.Domain.DTOs.Entities.Note;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces
{
    public interface INoteService
    {
        Task<GetNoteDto> GetNoteByIdAsync(int noteId);
        Task<List<GetNoteDto>> GetAllNotesAsync();
        Task<IEnumerable<GetNoteDto>> GetNotesByOrderIdAsync(int orderId);
        Task<int> CreateNoteAsync(CreateNoteDto noteDto);
        Task UpdateNoteAsync(int noteId, UpdateNoteDto noteDto);
        Task DeleteNoteAsync(int noteId);
    }
}
