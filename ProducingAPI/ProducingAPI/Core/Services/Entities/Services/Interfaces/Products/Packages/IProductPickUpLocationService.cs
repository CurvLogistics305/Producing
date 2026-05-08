using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.ProductPickUpLocation;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages
{
    public interface IProductPickUpLocationService
    {
        Task<(int ProductId, int PickUpLocationId)> CreateProductPickUpLocationAsync(CreateProductPickUpLocationDto productPickUpLocationDto);
        Task DeleteProductPickUpLocationAsync(int productId, int pickUpLocationId);
        Task<List<GetProductPickUpLocationDto>> GetAllProductPickUpLocationsAsync();
        Task<List<int>> GetPickUpLocationIdsByProductIdAsync(int productId);
        Task<List<int>> GetProductIdsByPickUpLocationIdAsync(int pickUpLocationId);
        Task<GetProductPickUpLocationDto> GetProductPickUpLocationAsync(int productId, int pickUpLocationId);
    }
}
