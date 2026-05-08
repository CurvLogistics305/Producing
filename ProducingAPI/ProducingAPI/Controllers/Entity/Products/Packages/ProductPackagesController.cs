using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Package.ProductPackage;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Packages;

namespace ProducingAPI.Controllers.Entity.Products.Packages
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductPackagesController : ControllerBase
    {
        private readonly IProductPackageService _productPackageService;

        public ProductPackagesController(IProductPackageService productPackageService)
        {
            _productPackageService = productPackageService;
        }

        [HttpGet("{productId}/{packageId}")]
        public async Task<IActionResult> GetProductPackage(int productId, int packageId)
        {
            try
            {
                var productPackage = await _productPackageService.GetProductPackageAsync(productId, packageId);
                return Ok(productPackage);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProductPackages()
        {
            var productPackages = await _productPackageService.GetAllProductPackagesAsync();
            return Ok(productPackages);
        }

        [HttpGet("products/{packageId}")]
        public async Task<IActionResult> GetProductsByPackageId(int packageId)
        {
            var productIds = await _productPackageService.GetProductsByPackageIdAsync(packageId);
            return Ok(productIds);
        }

        [HttpGet("packages/{productId}")]
        public async Task<IActionResult> GetPackagesByProductId(int productId)
        {
            var packageIds = await _productPackageService.GetPackagesByProductIdAsync(productId);
            return Ok(packageIds);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductPackage([FromBody] CreateProductPackageDto productPackageDto)
        {
            try
            {
                await _productPackageService.CreateProductPackageAsync(productPackageDto);
                return CreatedAtAction(nameof(GetProductPackage), new { productId = productPackageDto.ProductId, packageId = productPackageDto.PackageId }, productPackageDto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{productId}/{packageId}")]
        public async Task<IActionResult> DeleteProductPackage(int productId, int packageId)
        {
            try
            {
                await _productPackageService.DeleteProductPackageAsync(productId, packageId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
