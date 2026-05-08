using ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductStatus;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Products
{
    public interface IProductStatusService
    {
        Task<int> CreateProductStatusAsync(CreateProductStatusDto productStatusDto);
        Task DeleteProductStatusAsync(int productStatusId);
        Task<List<GetProductStatusDto>> GetAllProductStatusesAsync();
        Task<GetProductStatusDto> GetProductStatusByIdAsync(int productStatusId);
        Task UpdateProductStatusAsync(int productStatusId, UpdateProductStatusDto productStatusDto);

        //Seeder
        Task SeedDefaultProductStatusesAsync();
    }
}
