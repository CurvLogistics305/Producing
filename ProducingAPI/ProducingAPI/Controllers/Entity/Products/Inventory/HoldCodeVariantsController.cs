using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.HoldCodeVariant;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;

namespace ProducingAPI.Controllers.Entity.Products.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class HoldCodeVariantsController : ControllerBase
    {
        private readonly IHoldCodeVariantService _holdCodeVariantService;

        public HoldCodeVariantsController(IHoldCodeVariantService holdCodeVariantService)
        {
            _holdCodeVariantService = holdCodeVariantService;
        }

        [HttpGet("{holdCodeVariantId}")]
        public async Task<IActionResult> GetHoldCodeVariantById(int holdCodeVariantId)
        {
            var holdCodeVariant = await _holdCodeVariantService.GetHoldCodeVariantByIdAsync(holdCodeVariantId);

            if (holdCodeVariant == null)
                return NotFound();

            return Ok(holdCodeVariant);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllHoldCodeVariants()
        {
            var holdCodeVariants = await _holdCodeVariantService.GetAllHoldCodeVariantsAsync();
            return Ok(holdCodeVariants);
        }

        [HttpPost]
        public async Task<IActionResult> CreateHoldCodeVariant([FromBody] CreateHoldCodeVariantDto holdCodeVariantDto)
        {
            var createdHoldCodeVariantId = await _holdCodeVariantService.CreateHoldCodeVariantAsync(holdCodeVariantDto);
            return CreatedAtAction(nameof(GetHoldCodeVariantById), new { holdCodeVariantId = createdHoldCodeVariantId }, holdCodeVariantDto);
        }

        [HttpPut("{holdCodeVariantId}")]
        public async Task<IActionResult> UpdateHoldCodeVariant(int holdCodeVariantId, [FromBody] UpdateHoldCodeVariantDto holdCodeVariantDto)
        {
            await _holdCodeVariantService.UpdateHoldCodeVariantAsync(holdCodeVariantId, holdCodeVariantDto);
            return NoContent();
        }

        [HttpDelete("{holdCodeVariantId}")]
        public async Task<IActionResult> DeleteHoldCodeVariant(int holdCodeVariantId)
        {
            await _holdCodeVariantService.DeleteHoldCodeVariantAsync(holdCodeVariantId);
            return NoContent();
        }
    }
}
