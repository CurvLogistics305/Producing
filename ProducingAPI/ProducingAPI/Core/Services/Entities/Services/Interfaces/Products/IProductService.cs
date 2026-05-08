using ProducingAPI.Core.Domain.DTOs.Entities.Products;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Products
{
    public interface IProductService
    {
        Task<List<SearchItemDto>> SearchAsync(string query);
        Task<int> CreateProductAsync(CreateProductDto productDto);
        Task DeleteProductAsync(int productId);
        Task<List<GetProductDto>> GetAllProductsAsync();
        Task<PaginatedResult<GetProductDto>> GetProductsPaginatedAsync(ProductQueryParameters parameters);
        Task<GetProductDto> GetProductByIdAsync(int productId);
        Task UpdateProductAsync(int productId, UpdateProductDto productDto);

        Task<int> CreateCompleteProductAsync(CreateCompleteProductDto dto);
    }
}
