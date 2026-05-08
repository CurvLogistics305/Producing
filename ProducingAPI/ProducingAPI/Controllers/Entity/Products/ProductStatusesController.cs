using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductStatus;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;

namespace ProducingAPI.Controllers.Entity.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductStatusesController : ControllerBase
    {
        private readonly IProductStatusService _productStatusService;

        public ProductStatusesController(IProductStatusService productStatusService)
        {
            _productStatusService = productStatusService;
        }

        [HttpGet("{productStatusId}")]
        public async Task<IActionResult> GetProductStatusById(int productStatusId)
        {
            var productStatus = await _productStatusService.GetProductStatusByIdAsync(productStatusId);

            if (productStatus == null)
                return NotFound();

            return Ok(productStatus);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProductStatuses()
        {
            var productStatuses = await _productStatusService.GetAllProductStatusesAsync();
            return Ok(productStatuses);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductStatus([FromBody] CreateProductStatusDto productStatusDto)
        {
            var createdProductStatusId = await _productStatusService.CreateProductStatusAsync(productStatusDto);
            var createdProductStatus = await _productStatusService.GetProductStatusByIdAsync(createdProductStatusId);
            return CreatedAtAction(nameof(GetProductStatusById), new { productStatusId = createdProductStatusId }, createdProductStatus);
        }

        [HttpPut("{productStatusId}")]
        public async Task<IActionResult> UpdateProductStatus(int productStatusId, [FromBody] UpdateProductStatusDto productStatusDto)
        {
            await _productStatusService.UpdateProductStatusAsync(productStatusId, productStatusDto);
            return NoContent();
        }

        [HttpDelete("{productStatusId}")]
        public async Task<IActionResult> DeleteProductStatus(int productStatusId)
        {
            await _productStatusService.DeleteProductStatusAsync(productStatusId);
            return NoContent();
        }
    }
}
