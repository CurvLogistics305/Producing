using ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductAttribute;
using ProducingAPI.Core.Domain.DTOs.Product_.ProductAttribute;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products
{
    public interface IProductAttributeService
    {
        Task<GetProductAttributeDto> GetProductAttributeByIdAsync(int productId, int attributeId);
        Task<List<GetProductAttributeDto>> GetAllProductAttributesByProductIdAsync(int productId);
        Task CreateProductAttributeAsync(CreateProductAttributeDto productAttributeDto);
        Task DeleteProductAttributeAsync(int productId, int attributeId);
    }
}
