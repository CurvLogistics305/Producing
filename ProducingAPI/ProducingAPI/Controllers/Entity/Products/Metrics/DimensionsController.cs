using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Dimension;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;

namespace ProducingAPI.Controllers.Entity.Products.Metrics
{
    [Route("api/[controller]")]
    [ApiController]
    public class DimensionsController(IDimensionService dimensionService) : ControllerBase
    {
        private readonly IDimensionService _dimensionService = dimensionService;

        [HttpGet("{dimensionId}")]
        public async Task<IActionResult> GetDimensionById(int dimensionId)
        {
            var dimension = await _dimensionService.GetDimensionByIdAsync(dimensionId);

            if (dimension == null)
                return NotFound();

            return Ok(dimension);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDimensions()
        {
            var dimensions = await _dimensionService.GetAllDimensionsAsync();
            return Ok(dimensions);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDimension([FromBody] CreateDimensionDto dimensionDto)
        {
            var createdDimensionId = await _dimensionService.CreateDimensionAsync(dimensionDto);
            return CreatedAtAction(nameof(GetDimensionById), new { dimensionId = createdDimensionId }, dimensionDto);
        }

        [HttpPut("{dimensionId}")]
        public async Task<IActionResult> UpdateDimension(int dimensionId, [FromBody] UpdateDimensionDto dimensionDto)
        {
            await _dimensionService.UpdateDimensionAsync(dimensionId, dimensionDto);
            return NoContent();
        }

        [HttpDelete("{dimensionId}")]
        public async Task<IActionResult> DeleteDimension(int dimensionId)
        {
            await _dimensionService.DeleteDimensionAsync(dimensionId);
            return NoContent();
        }
    }
}
