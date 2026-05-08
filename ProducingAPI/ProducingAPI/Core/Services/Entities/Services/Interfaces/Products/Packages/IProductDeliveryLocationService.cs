using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.ProductDeliveryLocation;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages
{
    public interface IProductDeliveryLocationService
    {
        Task<(int ProductId, int DeliveryLocationId)> CreateProductDeliveryLocationAsync(CreateProductDeliveryLocationDto productDeliveryLocationDto);
        Task DeleteProductDeliveryLocationAsync(int productId, int deliveryLocationId);
        Task<List<GetProductDeliveryLocationDto>> GetAllProductDeliveryLocationsAsync();
        Task<List<int>> GetDeliveryLocationsByProductIdAsync(int productId);
        Task<GetProductDeliveryLocationDto> GetProductDeliveryLocationAsync(int productId, int deliveryLocationId);
        Task<List<int>> GetProductsByDeliveryLocationIdAsync(int deliveryLocationId);
    }
}
