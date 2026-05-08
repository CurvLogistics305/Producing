using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.ProductPickUpLocation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Packages
{
    public class ProductPickUpLocationService(
            IProductPickUpLocationRepository productPickUpLocationRepository,
            IProductService productService,
            IPickUpLocationService pickUpLocationService) : IProductPickUpLocationService
    {
        private readonly IProductPickUpLocationRepository _productPickUpLocationRepository = productPickUpLocationRepository;
        private readonly IProductService _productService = productService;
        private readonly IPickUpLocationService _pickUpLocationService = pickUpLocationService;

        public async Task<GetProductPickUpLocationDto> GetProductPickUpLocationAsync(int productId, int pickUpLocationId)
        {
            var productPickUpLocation = await _productPickUpLocationRepository.GetProductPickUpLocationAsync(productId, pickUpLocationId) ??
                throw new Exception("Product-PickUpLocation relationship not found");

            return new GetProductPickUpLocationDto
            {
                ProductId = productPickUpLocation.ProductId,
                PickUpLocationId = productPickUpLocation.PickUpLocationId
            };
        }

        public async Task<List<GetProductPickUpLocationDto>> GetAllProductPickUpLocationsAsync()
        {
            var productPickUpLocations = await _productPickUpLocationRepository.GetAllProductPickUpLocationsAsync();

            return productPickUpLocations.Select(ppl => new GetProductPickUpLocationDto
            {
                ProductId = ppl.ProductId,
                PickUpLocationId = ppl.PickUpLocationId
            }).ToList();
        }

        public async Task<List<int>> GetPickUpLocationIdsByProductIdAsync(int productId)
        {
            return await _productPickUpLocationRepository.GetPickUpLocationIdsByProductIdAsync(productId);
        }

        public async Task<List<int>> GetProductIdsByPickUpLocationIdAsync(int pickUpLocationId)
        {
            return await _productPickUpLocationRepository.GetProductIdsByPickUpLocationIdAsync(pickUpLocationId);
        }

        public async Task<(int ProductId, int PickUpLocationId)> CreateProductPickUpLocationAsync(CreateProductPickUpLocationDto productPickUpLocationDto)
        {
            var product = await _productService.GetProductByIdAsync(productPickUpLocationDto.ProductId);
            var pickUpLocation = await _pickUpLocationService.GetPickUpLocationByIdAsync(productPickUpLocationDto.PickUpLocationId);

            if (product == null || pickUpLocation == null)
                throw new Exception("Product or PickUpLocation not found");

            var productPickUpLocation = new ProductPickUpLocation
            {
                ProductId = productPickUpLocationDto.ProductId,
                PickUpLocationId = productPickUpLocationDto.PickUpLocationId
            };

            await _productPickUpLocationRepository.AddAsync(productPickUpLocation);

            return (productPickUpLocation.ProductId, pickUpLocation.PickUpLocationId);
        }

        public async Task DeleteProductPickUpLocationAsync(int productId, int pickUpLocationId)
        {
            await _productPickUpLocationRepository.DeleteProductPickUpLocationAsync(productId, pickUpLocationId);
        }
    }
}
