using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Weight;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;

namespace ProducingAPI.Controllers.Entity.Products.Metrics
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeightsController(IWeightService weightService) : ControllerBase
    {
        private readonly IWeightService _weightService = weightService;

        [HttpGet("{weightId}")]
        public async Task<IActionResult> GetWeightById(int weightId)
        {
            var weight = await _weightService.GetWeightByIdAsync(weightId);

            if (weight == null)
                return NotFound();

            return Ok(weight);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWeights()
        {
            var weights = await _weightService.GetAllWeightsAsync();
            return Ok(weights);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWeight([FromBody] CreateWeightDto weightDto)
        {
            var createdWeightId = await _weightService.CreateWeightAsync(weightDto);
            return Ok(createdWeightId);
        }

        [HttpPut("{weightId}")]
        public async Task<IActionResult> UpdateWeight(int weightId, [FromBody] UpdateWeightDto weightDto)
        {
            await _weightService.UpdateWeightAsync(weightId, weightDto);
            return NoContent();
        }

        [HttpDelete("{weightId}")]
        public async Task<IActionResult> DeleteWeight(int weightId)
        {
            await _weightService.DeleteWeightAsync(weightId);
            return NoContent();
        }
    }
}
