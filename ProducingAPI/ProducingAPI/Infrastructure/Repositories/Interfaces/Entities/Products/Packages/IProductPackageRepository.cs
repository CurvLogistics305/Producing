using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages
{
    public interface IProductPackageRepository : IBaseRepository<ProductPackage>
    {
        Task CreateProductPackageAsync(ProductPackage productPackage);
        Task DeleteProductPackageAsync(int productId, int packageId);
        Task<List<ProductPackage>> GetAllProductPackagesAsync();
        Task<List<ProductPackage>> GetPackagesByProductIdAsync(int productId);
        Task<ProductPackage> GetProductPackageAsync(int productId, int packageId);
        Task<List<ProductPackage>> GetProductsByPackageIdAsync(int packageId);
    }
}
