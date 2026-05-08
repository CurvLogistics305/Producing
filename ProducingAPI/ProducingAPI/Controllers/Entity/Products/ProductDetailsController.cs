using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Product_.ProductDetail;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;

namespace ProducingAPI.Controllers.Entity.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductDetailsController : ControllerBase
    {
        private readonly IProductDetailService _productDetailService;

        public ProductDetailsController(IProductDetailService productDetailService)
        {
            _productDetailService = productDetailService;
        }

        [HttpGet("{productDetailId}")]
        public async Task<IActionResult> GetProductDetailById(int productDetailId)
        {
            var productDetail = await _productDetailService.GetProductDetailByIdAsync(productDetailId);

            if (productDetail == null)
                return NotFound();

            return Ok(productDetail);
        }

        [HttpGet("by-product/{productId}")]
        public async Task<IActionResult> GetAllProductDetailsByProductId(int productId)
        {
            var productDetails = await _productDetailService.GetAllProductDetailsByProductIdAsync(productId);
            return Ok(productDetails);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductDetail([FromBody] CreateProductDetailDto productDetailDto)
        {
            await _productDetailService.CreateProductDetailAsync(productDetailDto);
            return CreatedAtAction(nameof(GetProductDetailById), new { productDetailId = productDetailDto.DetailType }, productDetailDto);
        }

        [HttpPut("{productDetailId}")]
        public async Task<IActionResult> UpdateProductDetail(int productDetailId, [FromBody] UpdateProductDetailDto productDetailDto)
        {
            await _productDetailService.UpdateProductDetailAsync(productDetailId, productDetailDto);
            return NoContent();
        }

        [HttpDelete("{productDetailId}")]
        public async Task<IActionResult> DeleteProductDetail(int productDetailId)
        {
            await _productDetailService.DeleteProductDetailAsync(productDetailId);
            return NoContent();
        }
    }
}
