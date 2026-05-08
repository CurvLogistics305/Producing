using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products
{
    public class ProductNoteRepository(ApplicationDbContext context) : BaseRepository<ProductNote>(context), IProductNoteRepository
    {

        // Custom query to get a specific ProductNote by both ProductId and NoteId
        public async Task<ProductNote> GetProductNoteByIdsAsync(int productId, int noteId)
        {
            return await _context.ProductNotes
                .Include(pn => pn.Product)  // Include related Product
                .Include(pn => pn.Note)     // Include related Note
                .FirstOrDefaultAsync(pn => pn.ProductId == productId && pn.NoteId == noteId);
        }

        // Custom query to get all ProductNotes by ProductId
        public async Task<List<ProductNote>> GetAllProductNotesByProductIdAsync(int productId)
        {
            return await _context.ProductNotes
                .Where(pn => pn.ProductId == productId)
                .Include(pn => pn.Note)     // Include related Note entity
                .ToListAsync();
        }

        // Custom delete by ProductId and NoteId
        public async Task DeleteAsync(int productId, int noteId)
        {
            var entity = await GetProductNoteByIdsAsync(productId, noteId);
            if (entity != null)
            {
                _context.Set<ProductNote>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
