using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.ShelfLife;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;

namespace ProducingAPI.Controllers.Entity.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShelfLivesController(IShelfLifeService shelfLifeService) : ControllerBase
    {
        private readonly IShelfLifeService _shelfLifeService = shelfLifeService;

        [HttpGet("{shelfLifeId}")]
        public async Task<IActionResult> GetShelfLifeById(int shelfLifeId)
        {
            var shelfLife = await _shelfLifeService.GetShelfLifeByIdAsync(shelfLifeId);

            if (shelfLife == null)
                return NotFound();

            return Ok(shelfLife);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllShelfLives()
        {
            var shelfLives = await _shelfLifeService.GetAllShelfLivesAsync();
            return Ok(shelfLives);
        }

        [HttpPost]
        public async Task<IActionResult> CreateShelfLife([FromBody] CreateShelfLifeDto shelfLifeDto)
        {
            var createdShelfLifeId = await _shelfLifeService.CreateShelfLifeAsync(shelfLifeDto);
            var createdShelfLife = await _shelfLifeService.GetShelfLifeByIdAsync(createdShelfLifeId);

            return CreatedAtAction(nameof(GetShelfLifeById), new { shelfLifeId = createdShelfLifeId }, createdShelfLife);
        }

        [HttpPut("{shelfLifeId}")]
        public async Task<IActionResult> UpdateShelfLife(int shelfLifeId, [FromBody] UpdateShelfLifeDto shelfLifeDto)
        {
            await _shelfLifeService.UpdateShelfLifeAsync(shelfLifeId, shelfLifeDto);
            return NoContent();
        }

        [HttpDelete("{shelfLifeId}")]
        public async Task<IActionResult> DeleteShelfLife(int shelfLifeId)
        {
            await _shelfLifeService.DeleteShelfLifeAsync(shelfLifeId);
            return NoContent();
        }
    }
}
