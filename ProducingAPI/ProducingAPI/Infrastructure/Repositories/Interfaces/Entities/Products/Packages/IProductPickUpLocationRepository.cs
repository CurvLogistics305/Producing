using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages
{
    public interface IProductPickUpLocationRepository : IBaseRepository<ProductPickUpLocation>
    {
        Task CreateProductPickUpLocationAsync(ProductPickUpLocation productPickUpLocation);
        Task DeleteProductPickUpLocationAsync(int productId, int pickUpLocationId);
        Task<List<ProductPickUpLocation>> GetAllProductPickUpLocationsAsync();
        Task<List<int>> GetPickUpLocationIdsByProductIdAsync(int productId);
        Task<List<int>> GetProductIdsByPickUpLocationIdAsync(int pickUpLocationId);
        Task<ProductPickUpLocation> GetProductPickUpLocationAsync(int productId, int pickUpLocationId);
    }
}
