using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities
{
    public class NoteRepository(ApplicationDbContext context) : BaseRepository<Note>(context), INoteRepository
    {
        public async Task<IEnumerable<Note>> GetNotesByOrderIdAsync(int orderId)
        {
            return await _context.Notes
                .Where(n => n.OrderId == orderId)
                .Include(n => n.CreatedBy)
                .Include(n => n.UpdatedBy)
                .OrderBy(n => n.CreatedDate)
                .ToListAsync();
        }
    }
}
