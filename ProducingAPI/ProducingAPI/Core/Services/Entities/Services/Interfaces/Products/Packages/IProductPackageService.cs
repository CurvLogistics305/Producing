using ProducingAPI.Core.Domain.DTOs.Entities.Products.Package.ProductPackage;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages
{
    public interface IProductPackageService
    {
        Task CreateProductPackageAsync(CreateProductPackageDto productPackageDto);
        Task DeleteProductPackageAsync(int productId, int packageId);
        Task<List<GetProductPackageDto>> GetAllProductPackagesAsync();
        Task<List<int>> GetPackagesByProductIdAsync(int productId);
        Task<GetProductPackageDto> GetProductPackageAsync(int productId, int packageId);
        Task<List<int>> GetProductsByPackageIdAsync(int packageId);
    }
}
