using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Quantity;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;

namespace ProducingAPI.Controllers.Entity.Products.Metrics
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuantitiesController(IQuantityService quantityService) : ControllerBase
    {
        private readonly IQuantityService _quantityService = quantityService;

        [HttpGet("{quantityId}")]
        public async Task<IActionResult> GetQuantityById(int quantityId)
        {
            var quantity = await _quantityService.GetQuantityByIdAsync(quantityId);

            if (quantity == null)
                return NotFound();

            return Ok(quantity);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllQuantities()
        {
            var quantities = await _quantityService.GetAllQuantitiesAsync();
            return Ok(quantities);
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuantity([FromBody] CreateQuantityDto quantityDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdQuantityId = await _quantityService.CreateQuantityAsync(quantityDto);
            var quantity = await _quantityService.GetQuantityByIdAsync(createdQuantityId);
            return CreatedAtAction(nameof(GetQuantityById), new { quantityId = createdQuantityId }, quantity);
        }

        [HttpPut("{quantityId}")]
        public async Task<IActionResult> UpdateQuantity(int quantityId, [FromBody] UpdateQuantityDto quantityDto)
        {
            await _quantityService.UpdateQuantityAsync(quantityId, quantityDto);
            return NoContent();
        }

        [HttpDelete("{quantityId}")]
        public async Task<IActionResult> DeleteQuantity(int quantityId)
        {
            await _quantityService.DeleteQuantityAsync(quantityId);
            return NoContent();
        }
    }
}
