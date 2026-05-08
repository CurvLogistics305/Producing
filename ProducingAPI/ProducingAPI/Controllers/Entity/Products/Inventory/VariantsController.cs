using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.Variant;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;

namespace ProducingAPI.Controllers.Entity.Products.Inventory
{
    [ApiController]
    [Route("api/[controller]")]
    public class VariantsController : ControllerBase
    {
        private readonly IVariantService _variantService;

        public VariantsController(IVariantService variantService)
        {
            _variantService = variantService;
        }

        [HttpGet("{variantId}")]
        public async Task<IActionResult> GetVariantById(int variantId)
        {
            var variant = await _variantService.GetVariantByIdAsync(variantId);

            if (variant == null)
                return NotFound();

            return Ok(variant);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllVariants()
        {
            var variants = await _variantService.GetAllVariantsAsync();
            return Ok(variants);
        }

        [HttpPost]
        public async Task<IActionResult> CreateVariant([FromBody] CreateVariantDto variantDto)
        {
            var createdVariantId = await _variantService.CreateVariantAsync(variantDto);
            return CreatedAtAction(nameof(GetVariantById), new { variantId = createdVariantId }, variantDto);
        }

        [HttpPut("{variantId}")]
        public async Task<IActionResult> UpdateVariant(int variantId, [FromBody] UpdateVariantDto variantDto)
        {
            await _variantService.UpdateVariantAsync(variantId, variantDto);
            return NoContent();
        }

        [HttpDelete("{variantId}")]
        public async Task<IActionResult> DeleteVariant(int variantId)
        {
            await _variantService.DeleteVariantAsync(variantId);
            return NoContent();
        }
    }
}
