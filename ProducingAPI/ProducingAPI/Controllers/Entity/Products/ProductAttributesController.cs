using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Product_.ProductAttribute;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;

namespace ProducingAPI.Controllers.Entity.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAttributeController : ControllerBase
    {
        private readonly IProductAttributeService _productAttributeService;

        public ProductAttributeController(IProductAttributeService productAttributeService)
        {
            _productAttributeService = productAttributeService;
        }

        [HttpGet("{productId}/{attributeId}")]
        public async Task<IActionResult> GetProductAttributeByIds(int productId, int attributeId)
        {
            try
            {
                var productAttribute = await _productAttributeService.GetProductAttributeByIdAsync(productId, attributeId);

                if (productAttribute == null)
                    return NotFound();

                return Ok(productAttribute);
            }
            catch (Exception ex)
            {
                // Log exception (if you have logging)
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("by-product/{productId}")]
        public async Task<IActionResult> GetAllProductAttributesByProductId(int productId)
        {
            try
            {
                var productAttributes = await _productAttributeService.GetAllProductAttributesByProductIdAsync(productId);
                return Ok(productAttributes);
            }
            catch (Exception ex)
            {
                // Log exception
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductAttribute([FromBody] CreateProductAttributeDto productAttributeDto)
        {
            if (productAttributeDto == null || !ModelState.IsValid)
                return BadRequest("Invalid product-attribute data.");

            try
            {
                await _productAttributeService.CreateProductAttributeAsync(productAttributeDto);
                return CreatedAtAction(nameof(GetProductAttributeByIds), new { productId = productAttributeDto.ProductId, attributeId = productAttributeDto.AttributeId }, productAttributeDto);
            }
            catch (Exception ex)
            {
                // Log exception
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{productId}/{attributeId}")]
        public async Task<IActionResult> DeleteProductAttribute(int productId, int attributeId)
        {
            try
            {
                await _productAttributeService.DeleteProductAttributeAsync(productId, attributeId);
                return NoContent();
            }
            catch (Exception ex)
            {
                // Log exception
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
