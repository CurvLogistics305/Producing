using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Note;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;

namespace ProducingAPI.Controllers.Entity
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController(INoteService noteService) : ControllerBase
    {
        private readonly INoteService _noteService = noteService;

        // GET: api/Notes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetNoteDto>>> GetNotes()
        {
            var notes = await _noteService.GetAllNotesAsync();
            return Ok(notes);
        }

        // GET: api/Notes/by-order/5
        [HttpGet("by-order/{orderId}")]
        public async Task<ActionResult<IEnumerable<GetNoteDto>>> GetNotesByOrderId(int orderId)
        {
            var notes = await _noteService.GetNotesByOrderIdAsync(orderId);
            return Ok(notes);
        }

        // GET: api/Notes/5
        [HttpGet("{noteId}")]
        public async Task<IActionResult> GetNoteById(int noteId)
        {
            var note = await _noteService.GetNoteByIdAsync(noteId);

            if (note == null)
                return NotFound();

            return Ok(note);
        }

        // POST: api/Notes
        [HttpPost]
        public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto noteDto)
        {
            var createdNoteId = await _noteService.CreateNoteAsync(noteDto);
            return CreatedAtAction(nameof(GetNoteById), new { noteId = createdNoteId }, noteDto);
        }

        // PUT: api/Notes/5
        [HttpPut("{noteId}")]
        public async Task<IActionResult> UpdateNote(int noteId, [FromBody] UpdateNoteDto noteDto)
        {
            await _noteService.UpdateNoteAsync(noteId, noteDto);
            return NoContent();
        }

        // DELETE: api/Notes/5
        [HttpDelete("{noteId}")]
        public async Task<IActionResult> DeleteNote(int noteId)
        {
            await _noteService.DeleteNoteAsync(noteId);
            return NoContent();
        }
    }
}
