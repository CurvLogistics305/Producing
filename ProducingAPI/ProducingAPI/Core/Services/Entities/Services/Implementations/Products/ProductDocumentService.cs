using ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductDocument;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products
{
    public class ProductDocumentService(
                    IProductDocumentRepository productDocumentRepository
                    ) : IProductDocumentService
    {
        private readonly IProductDocumentRepository _productDocumentRepository = productDocumentRepository;

        public async Task<List<GetProductDocumentDto>> GetAllProductDocumentsAsync()
        {
            var productDocuments = await _productDocumentRepository.GetAllProductDocumentsAsync();

            return [.. productDocuments.Select(pd => new GetProductDocumentDto
            {
                ProductDocumentId = pd.ProductDocumentId,
                ProductId = pd.ProductId,
                DocumentId = pd.DocumentId
            })];
        }

        public async Task<List<int>> GetProductIdsByDocumentIdAsync(int documentId)
        {
            var productDocuments = await _productDocumentRepository.GetProductsByDocumentIdAsync(documentId);
            return [.. productDocuments.Select(pd => pd.ProductId)];
        }

        public async Task<List<int>> GetDocumentIdsByProductIdAsync(int productId)
        {
            var productDocuments = await _productDocumentRepository.GetDocumentsByProductIdAsync(productId);
            return [.. productDocuments.Select(pd => pd.DocumentId)];
        }

        public async Task CreateProductDocumentAsync(CreateProductDocumentDto productDocumentDto)
        {
            var productDocument = new ProductDocument
            {
                ProductId = productDocumentDto.ProductId,
                DocumentId = productDocumentDto.DocumentId
            };

            await _productDocumentRepository.CreateProductDocumentAsync(productDocument);
        }

        public async Task CreateProductDocumentsAsync(int productId, List<int> documentIds)
        {
            var productDocuments = documentIds.Select(documentId => new ProductDocument
            {
                ProductId = productId,
                DocumentId = documentId
            }).ToList();

            await _productDocumentRepository.CreateProductDocumentsAsync(productDocuments);
        }

        public async Task DeleteProductDocumentAsync(int productId, int documentId)
        {
            await _productDocumentRepository.DeleteProductDocumentAsync(productId, documentId);
        }
    }
}
