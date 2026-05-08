using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.QueryParameters;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;

namespace ProducingAPI.Controllers.Entity.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService productService) : ControllerBase
    {
        private readonly IProductService _productService = productService;

        [HttpGet("{productId}")]
        public async Task<IActionResult> GetProductById(int productId)
        {
            var product = await _productService.GetProductByIdAsync(productId);

            if (product == null)
                return NotFound();

            return Ok(product);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedProducts([FromQuery] ProductQueryParameters parameters)
        {
            var result = await _productService.GetProductsPaginatedAsync(parameters);
            return Ok(result);
        }

        //NOTE: TO BE IGNORED
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products ?? []);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto productDto)
        {
            var createdProductId = await _productService.CreateProductAsync(productDto);
            var createdProduct = await _productService.GetProductByIdAsync(createdProductId);

            return CreatedAtAction(nameof(GetProductById), new { productId = createdProductId }, createdProduct);
        }

        [HttpPut("{productId}")]
        public async Task<IActionResult> UpdateProduct(int productId, [FromBody] UpdateProductDto productDto)
        {
            await _productService.UpdateProductAsync(productId, productDto);
            return NoContent();
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> DeleteProduct(int productId)
        {
            await _productService.DeleteProductAsync(productId);
            return NoContent();
        }

        [HttpPost("CreateCompleteProduct")]
        public async Task<IActionResult> CreateCompleteProduct([FromBody] CreateCompleteProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var productId = await _productService.CreateCompleteProductAsync(dto);
                var createdProduct = await _productService.GetProductByIdAsync(productId);

                if (createdProduct == null)
                    return NotFound("Created Product not found.");

                return CreatedAtAction(nameof(GetProductById), new { productId }, createdProduct);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
