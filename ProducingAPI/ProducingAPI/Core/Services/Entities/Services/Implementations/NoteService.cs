using ProducingAPI.Core.Domain.DTOs.Entities.Note;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.Entities.BusinessEntity;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations
{
    public class NoteService(INoteRepository noteRepository) : INoteService
    {
        private readonly INoteRepository _noteRepository = noteRepository;

        public async Task<GetNoteDto> GetNoteByIdAsync(int noteId)
        {
            var note = await _noteRepository.GetByIdAsync(noteId);
            return note == null
                ? throw new Exception("Note not found")
                : MapToDto(note);
        }

        public async Task<List<GetNoteDto>> GetAllNotesAsync()
        {
            var notes = await _noteRepository.GetAllAsync();
            return [.. notes.Select(MapToDto)];
        }

        public async Task<IEnumerable<GetNoteDto>> GetNotesByOrderIdAsync(int orderId)
        {
            var notes = await _noteRepository.GetNotesByOrderIdAsync(orderId);
            return notes.Select(MapToDto);
        }

        public async Task<int> CreateNoteAsync(CreateNoteDto noteDto)
        {
            var note = new Note
            {
                Content = noteDto.Content,
                OrderId = noteDto.OrderId,
                CreatedById = noteDto.CreatedById,
                UpdatedById = noteDto.CreatedById,
                CreatedDate = DateTime.UtcNow,
                LastUpdatedOn = DateTime.UtcNow
            };

            await _noteRepository.AddAsync(note);

            return note.NoteId;
        }

        public async Task UpdateNoteAsync(int noteId, UpdateNoteDto noteDto)
        {
            var note = await _noteRepository.GetByIdAsync(noteId) ?? throw new Exception("Note not found");
            note.Content = noteDto.Content;
            note.LastUpdatedOn = DateTime.UtcNow;

            await _noteRepository.UpdateAsync(note);
        }

        public async Task DeleteNoteAsync(int noteId)
        {
            await _noteRepository.DeleteAsync(noteId);
        }

        private static GetNoteDto MapToDto(Note note) => new()
        {
            NoteId = note.NoteId,
            Content = note.Content,
            OrderId = note.OrderId,
            CreatedById = note.CreatedById,
            CreatedBy = note.CreatedBy == null ? null : new GetUserDto
            {
                UserId = note.CreatedById,
                FirstName = note.CreatedBy.FirstName,
                LastName = note.CreatedBy.LastName,
                Email = note.CreatedBy.Email,
                Title = note.CreatedBy.Title,
                AvatarUrl = note.CreatedBy.AvatarUrl
            },
            UpdatedById = note.UpdatedById,
            UpdatedBy = note.UpdatedBy == null ? null : new GetUserDto
            {
                UserId = note.UpdatedById,
                FirstName = note.UpdatedBy.FirstName,
                LastName = note.UpdatedBy.LastName,
                Email = note.UpdatedBy.Email,
                Title = note.UpdatedBy.Title,
                AvatarUrl = note.UpdatedBy.AvatarUrl
            },
            CreatedDate = note.CreatedDate,
            LastUpdatedOn = note.LastUpdatedOn
        };
    }
}
