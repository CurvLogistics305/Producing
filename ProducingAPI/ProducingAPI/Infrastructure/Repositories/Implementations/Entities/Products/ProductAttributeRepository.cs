using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.Products;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products
{
    public class ProductAttributeRepository : BaseRepository<ProductAttribute>, IProductAttributeRepository
    {
        public ProductAttributeRepository(ApplicationDbContext context) : base(context)
        {
        }

        // Custom query to get a ProductAttribute by both ProductId and AttributeId
        public async Task<ProductAttribute> GetByIdAsync(int productId, int attributeId)
        {
            return await _context.Set<ProductAttribute>()
                .Include(pa => pa.Product)  // Load related Product
                .Include(pa => pa.Attribute) // Load related Attribute
                .FirstOrDefaultAsync(pa => pa.ProductId == productId && pa.AttributeId == attributeId);
        }

        // Custom query to get all ProductAttributes by ProductId
        public async Task<List<ProductAttribute>> GetAllByProductIdAsync(int productId)
        {
            return await _context.Set<ProductAttribute>()
                .Where(pa => pa.ProductId == productId)
                .Include(pa => pa.Attribute) // Include related Attribute entity
                .ToListAsync();
        }

        public async Task DeleteAsync(int productId, int attributeId)
        {
            var entity = await GetByIdAsync(productId, attributeId);
            if (entity != null)
            {
                _context.Set<ProductAttribute>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
