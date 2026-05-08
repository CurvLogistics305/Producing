using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products
{
    public class ProductDocumentRepository(ApplicationDbContext context) : BaseRepository<ProductDocument>(context), IProductDocumentRepository
    {
        public async Task CreateProductDocumentAsync(ProductDocument productDocument)
        {
            _context.ProductDocuments.Add(productDocument);
            await _context.SaveChangesAsync();
        }

        public async Task CreateProductDocumentsAsync(List<ProductDocument> productDocuments)
        {
            await _context.ProductDocuments.AddRangeAsync(productDocuments);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductDocumentAsync(int productId, int documentId)
        {
            var productDocument = await GetProductDocumentAsync(productId, documentId);

            if (productDocument != null)
            {
                _context.ProductDocuments.Remove(productDocument);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<ProductDocument>> GetAllProductDocumentsAsync()
        {
            return await _context.ProductDocuments
                .Include(pd => pd.Product)
                .Include(pd => pd.Document)
                .ToListAsync();
        }

        public async Task<ProductDocument> GetProductDocumentAsync(int productId, int documentId)
        {
            return await _context.ProductDocuments
                .Include(pd => pd.Product)
                .Include(pd => pd.Document)
                .FirstOrDefaultAsync(pd => pd.ProductId == productId && pd.DocumentId == documentId);
        }

        public async Task<List<ProductDocument>> GetDocumentsByProductIdAsync(int ProductId)
        {
            return await _context.ProductDocuments
                .Include(pd => pd.Document)
                .Where(pd => pd.ProductId == ProductId)
                .ToListAsync();
        }

        public async Task<List<ProductDocument>> GetProductsByDocumentIdAsync(int documentId)
        {
            return await _context.ProductDocuments
                .Include(pd => pd.Product)
                .Where(pd => pd.DocumentId == documentId)
                .ToListAsync();
        }
    }
}
