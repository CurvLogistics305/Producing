using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.ProductDeliveryLocation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Packages
{
    public class ProductDeliveryLocationService : IProductDeliveryLocationService
    {
        private readonly IProductDeliveryLocationRepository _productDeliveryLocationRepository;
        private readonly IProductService _productService;
        private readonly IDeliveryLocationService _deliveryLocationService;

        public ProductDeliveryLocationService(
            IProductDeliveryLocationRepository productDeliveryLocationRepository,
            IProductService productService,
            IDeliveryLocationService deliveryLocationService)
        {
            _productDeliveryLocationRepository = productDeliveryLocationRepository;
            _productService = productService;
            _deliveryLocationService = deliveryLocationService;
        }

        public async Task<GetProductDeliveryLocationDto> GetProductDeliveryLocationAsync(int productId, int deliveryLocationId)
        {
            var productDeliveryLocation = await _productDeliveryLocationRepository.GetProductDeliveryLocationAsync(productId, deliveryLocationId)
                ?? throw new Exception("Product-DeliveryLocation relationship not found");

            return new GetProductDeliveryLocationDto
            {
                ProductId = productDeliveryLocation.ProductId,
                DeliveryLocationId = productDeliveryLocation.DeliveryLocationId
            };
        }

        public async Task<List<GetProductDeliveryLocationDto>> GetAllProductDeliveryLocationsAsync()
        {
            var productDeliveryLocations = await _productDeliveryLocationRepository.GetAllAsync();

            return productDeliveryLocations.Select(pdl => new GetProductDeliveryLocationDto
            {
                ProductId = pdl.ProductId,
                DeliveryLocationId = pdl.DeliveryLocationId
            }).ToList();
        }

        public async Task<List<int>> GetProductsByDeliveryLocationIdAsync(int deliveryLocationId)
        {
            var productDeliveryLocations = await _productDeliveryLocationRepository.GetProductsByDeliveryLocationIdAsync(deliveryLocationId);
            return productDeliveryLocations.Select(pdl => pdl.ProductId).ToList();
        }

        public async Task<List<int>> GetDeliveryLocationsByProductIdAsync(int productId)
        {
            var productDeliveryLocations = await _productDeliveryLocationRepository.GetDeliveryLocationsByProductIdAsync(productId);
            return productDeliveryLocations.Select(pdl => pdl.DeliveryLocationId).ToList();
        }

        public async Task<(int ProductId, int DeliveryLocationId)> CreateProductDeliveryLocationAsync(CreateProductDeliveryLocationDto productDeliveryLocationDto)
        {
            _ = await _productService.GetProductByIdAsync(productDeliveryLocationDto.ProductId)
                ?? throw new Exception("Product not found");

            _ = await _deliveryLocationService.GetDeliveryLocationByIdAsync(productDeliveryLocationDto.DeliveryLocationId)
                ?? throw new Exception("Delivery location not found");

            var productDeliveryLocation = new ProductDeliveryLocation
            {
                ProductId = productDeliveryLocationDto.ProductId,
                DeliveryLocationId = productDeliveryLocationDto.DeliveryLocationId
            };

            await _productDeliveryLocationRepository.AddAsync(productDeliveryLocation);

            return (productDeliveryLocation.ProductId, productDeliveryLocation.DeliveryLocationId);
        }

        public async Task DeleteProductDeliveryLocationAsync(int productId, int deliveryLocationId)
        {
            await _productDeliveryLocationRepository.DeleteProductDeliveryLocationAsync(productId, deliveryLocationId);
        }
    }
}
