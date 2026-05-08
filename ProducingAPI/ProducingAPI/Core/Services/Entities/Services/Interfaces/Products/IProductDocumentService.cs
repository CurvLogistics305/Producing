using ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductDocument;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products
{
    public interface IProductDocumentService
    {
        Task CreateProductDocumentAsync(CreateProductDocumentDto productDocumentDto);
        Task CreateProductDocumentsAsync(int productId, List<int> documentIds); // Bulk Insert
        Task DeleteProductDocumentAsync(int productId, int documentId);
        Task<List<GetProductDocumentDto>> GetAllProductDocumentsAsync();
        Task<List<int>> GetDocumentIdsByProductIdAsync(int productId);
        Task<List<int>> GetProductIdsByDocumentIdAsync(int documentId);
    }
}
