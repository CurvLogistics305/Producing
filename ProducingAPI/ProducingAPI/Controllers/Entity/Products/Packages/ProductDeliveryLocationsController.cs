using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.ProductDeliveryLocation;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;

namespace ProducingAPI.Controllers.Entity.Products.Packages
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductDeliveryLocationsController : ControllerBase
    {
        private readonly IProductDeliveryLocationService _productDeliveryLocationService;

        public ProductDeliveryLocationsController(IProductDeliveryLocationService productDeliveryLocationService)
        {
            _productDeliveryLocationService = productDeliveryLocationService;
        }

        [HttpGet("{productId}/{deliveryLocationId}")]
        public async Task<IActionResult> GetProductDeliveryLocation(int productId, int deliveryLocationId)
        {
            var productDeliveryLocation = await _productDeliveryLocationService.GetProductDeliveryLocationAsync(productId, deliveryLocationId);

            if (productDeliveryLocation == null)
                return NotFound();

            return Ok(productDeliveryLocation);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProductDeliveryLocations()
        {
            var productDeliveryLocations = await _productDeliveryLocationService.GetAllProductDeliveryLocationsAsync();
            return Ok(productDeliveryLocations);
        }

        [HttpGet("products/{deliveryLocationId}")]
        public async Task<IActionResult> GetProductsByDeliveryLocationId(int deliveryLocationId)
        {
            var productIds = await _productDeliveryLocationService.GetProductsByDeliveryLocationIdAsync(deliveryLocationId);
            return Ok(productIds);
        }

        [HttpGet("delivery-locations/{productId}")]
        public async Task<IActionResult> GetDeliveryLocationsByProductId(int productId)
        {
            var deliveryLocationIds = await _productDeliveryLocationService.GetDeliveryLocationsByProductIdAsync(productId);
            return Ok(deliveryLocationIds);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductDeliveryLocation([FromBody] CreateProductDeliveryLocationDto productDeliveryLocationDto)
        {
            var (productId, deliveryLocationId) = await _productDeliveryLocationService.CreateProductDeliveryLocationAsync(productDeliveryLocationDto);

            return CreatedAtAction(
                nameof(GetProductDeliveryLocation),
                new { productId = productDeliveryLocationDto.ProductId, deliveryLocationId = productDeliveryLocationDto.DeliveryLocationId },
                productDeliveryLocationDto);
        }

        [HttpDelete("{productId}/{deliveryLocationId}")]
        public async Task<IActionResult> DeleteProductDeliveryLocation(int productId, int deliveryLocationId)
        {
            await _productDeliveryLocationService.DeleteProductDeliveryLocationAsync(productId, deliveryLocationId);
            return NoContent();
        }
    }
}
