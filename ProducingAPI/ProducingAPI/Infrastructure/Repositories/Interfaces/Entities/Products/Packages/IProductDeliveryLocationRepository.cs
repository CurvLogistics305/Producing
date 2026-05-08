using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages
{
    public interface IProductDeliveryLocationRepository : IBaseRepository<ProductDeliveryLocation>
    {
        Task DeleteProductDeliveryLocationAsync(int productId, int deliveryLocationId);
        Task<List<ProductDeliveryLocation>> GetDeliveryLocationsByProductIdAsync(int productId);
        Task<ProductDeliveryLocation> GetProductDeliveryLocationAsync(int productId, int deliveryLocationId);
        Task<List<ProductDeliveryLocation>> GetProductsByDeliveryLocationIdAsync(int deliveryLocationId);
    }
}
