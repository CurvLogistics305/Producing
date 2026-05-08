using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.ProductPickUpLocation;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;

namespace ProducingAPI.Controllers.Entity.Products.Packages
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductPickUpLocationsController : ControllerBase
    {
        private readonly IProductPickUpLocationService _productPickUpLocationService;

        public ProductPickUpLocationsController(IProductPickUpLocationService productPickUpLocationService)
        {
            _productPickUpLocationService = productPickUpLocationService;
        }

        [HttpGet("{productId}/{pickUpLocationId}")]
        public async Task<IActionResult> GetProductPickUpLocation(int productId, int pickUpLocationId)
        {
            var productPickUpLocation = await _productPickUpLocationService.GetProductPickUpLocationAsync(productId, pickUpLocationId);

            if (productPickUpLocation == null)
                return NotFound();

            return Ok(productPickUpLocation);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProductPickUpLocations()
        {
            var productPickUpLocations = await _productPickUpLocationService.GetAllProductPickUpLocationsAsync();
            return Ok(productPickUpLocations);
        }

        [HttpGet("pickup-locations/{productId}")]
        public async Task<IActionResult> GetPickUpLocationIdsByProductId(int productId)
        {
            var pickUpLocationIds = await _productPickUpLocationService.GetPickUpLocationIdsByProductIdAsync(productId);

            if (pickUpLocationIds == null || !pickUpLocationIds.Any())
                return NotFound();

            return Ok(pickUpLocationIds);
        }

        [HttpGet("products/{pickUpLocationId}")]
        public async Task<IActionResult> GetProductIdsByPickUpLocationId(int pickUpLocationId)
        {
            var productIds = await _productPickUpLocationService.GetProductIdsByPickUpLocationIdAsync(pickUpLocationId);

            if (productIds == null || !productIds.Any())
                return NotFound();

            return Ok(productIds);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductPickUpLocation([FromBody] CreateProductPickUpLocationDto productPickUpLocationDto)
        {
            var (ProductId, PickUpLocationId) = await _productPickUpLocationService.CreateProductPickUpLocationAsync(productPickUpLocationDto);

            return CreatedAtAction(
                nameof(GetProductPickUpLocation),
                new
                {
                    productId = productPickUpLocationDto.ProductId,
                    pickUpLocationId = productPickUpLocationDto.PickUpLocationId
                },
                productPickUpLocationDto);
        }

        [HttpDelete("{productId}/{pickUpLocationId}")]
        public async Task<IActionResult> DeleteProductPickUpLocation(int productId, int pickUpLocationId)
        {
            await _productPickUpLocationService.DeleteProductPickUpLocationAsync(productId, pickUpLocationId);
            return NoContent();
        }
    }
}
