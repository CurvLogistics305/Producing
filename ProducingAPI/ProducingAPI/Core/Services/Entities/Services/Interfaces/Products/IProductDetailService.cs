using ProducingAPI.Core.Domain.DTOs.Product_.ProductDetail;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products
{
    public interface IProductDetailService
    {
        Task<GetProductDetailDto> GetProductDetailByIdAsync(int productDetailId);
        Task<List<GetProductDetailDto>> GetAllProductDetailsByProductIdAsync(int productId);
        Task CreateProductDetailAsync(CreateProductDetailDto productDetailDto);
        Task UpdateProductDetailAsync(int productDetailId, UpdateProductDetailDto productDetailDto);
        Task DeleteProductDetailAsync(int productDetailId);
    }
}
