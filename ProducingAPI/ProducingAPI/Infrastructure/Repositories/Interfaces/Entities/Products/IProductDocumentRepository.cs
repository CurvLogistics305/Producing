using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products
{
    public interface IProductDocumentRepository : IBaseRepository<ProductDocument>
    {
        Task CreateProductDocumentAsync(ProductDocument productDocument);
        Task CreateProductDocumentsAsync(List<ProductDocument> productDocuments); // Bulk Insert
        Task DeleteProductDocumentAsync(int productId, int documentId);
        Task<List<ProductDocument>> GetAllProductDocumentsAsync();
        Task<List<ProductDocument>> GetDocumentsByProductIdAsync(int productId);
        Task<ProductDocument> GetProductDocumentAsync(int productId, int documentId);
        Task<List<ProductDocument>> GetProductsByDocumentIdAsync(int documentId);
    }
}
