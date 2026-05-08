using ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductAttribute;
using ProducingAPI.Core.Domain.DTOs.Product_.ProductAttribute;
using ProducingAPI.Core.Domain.Entities.Products;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products
{
    public class ProductAttributeService(
        IProductAttributeRepository productAttributeRepository,
        IProductService productService,
        IAttributeService attributeService) : IProductAttributeService
    {
        private readonly IProductAttributeRepository _productAttributeRepository = productAttributeRepository;
        private readonly IProductService _productService = productService;
        private readonly IAttributeService _attributeService = attributeService;

        // Get a specific ProductAttribute by ProductId and AttributeId
        public async Task<GetProductAttributeDto> GetProductAttributeByIdAsync(int productId, int attributeId)
        {
            var productAttribute = await _productAttributeRepository.GetByIdAsync(productId, attributeId);
            return productAttribute == null
                ? throw new Exception("ProductAttribute not found")
                : new GetProductAttributeDto
                {
                    ProductId = productAttribute.ProductId,
                    ProductName = (await _productService.GetProductByIdAsync(productId)).Name,
                    AttributeId = productAttribute.AttributeId,
                    AttributeName = (await _attributeService.GetAttributeByIdAsync(attributeId)).Name
                };
        }

        // Get all ProductAttributes by ProductId
        public async Task<List<GetProductAttributeDto>> GetAllProductAttributesByProductIdAsync(int productId)
        {
            var productAttributes = await _productAttributeRepository.GetAllByProductIdAsync(productId);
            var product = await _productService.GetProductByIdAsync(productId);

            var productAttributeDtos = await Task.WhenAll(productAttributes.Select(async pa => new GetProductAttributeDto
            {
                ProductId = pa.ProductId,
                ProductName = product.Name,
                AttributeId = pa.AttributeId,
                AttributeName = (await _attributeService.GetAttributeByIdAsync(pa.AttributeId)).Name
            }));

            return [.. productAttributeDtos];
        }

        // Create a new ProductAttribute
        public async Task CreateProductAttributeAsync(CreateProductAttributeDto productAttributeDto)
        {
            _ = await _productService.GetProductByIdAsync(productAttributeDto.ProductId) ??
                throw new Exception("Product not found");

            _ = await _attributeService.GetAttributeByIdAsync(productAttributeDto.AttributeId) ??
                throw new Exception("Attribute not found");

            var productAttribute = new ProductAttribute
            {
                ProductId = productAttributeDto.ProductId,
                AttributeId = productAttributeDto.AttributeId
            };

            await _productAttributeRepository.AddAsync(productAttribute);
        }

        // Delete a ProductAttribute by ProductId and AttributeId
        public async Task DeleteProductAttributeAsync(int productId, int attributeId)
        {
            // Custom delete method in the repository
            await _productAttributeRepository.DeleteAsync(productId, attributeId);
        }
    }
}
