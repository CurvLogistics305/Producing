using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.SpecialCondition;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;

namespace ProducingAPI.Controllers.Entity.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialConditionsController(ISpecialConditionService specialConditionService) : ControllerBase
    {
        private readonly ISpecialConditionService _specialConditionService = specialConditionService;

        [HttpGet("{specialConditionId}")]
        public async Task<IActionResult> GetSpecialConditionById(int specialConditionId)
        {
            var specialCondition = await _specialConditionService.GetSpecialConditionByIdAsync(specialConditionId);

            if (specialCondition == null)
                return NotFound();

            return Ok(specialCondition);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSpecialConditions()
        {
            var specialConditions = await _specialConditionService.GetAllSpecialConditionsAsync();
            return Ok(specialConditions);
        }

        [HttpPost]
        public async Task<IActionResult> CreateSpecialCondition([FromBody] CreateSpecialConditionDto specialConditionDto)
        {
            var createdSpecialConditionId = await _specialConditionService.CreateSpecialConditionAsync(specialConditionDto);
            var createdSpecialCondition = await _specialConditionService.GetSpecialConditionByIdAsync(createdSpecialConditionId);

            return CreatedAtAction(nameof(GetSpecialConditionById), new { specialConditionId = createdSpecialConditionId }, createdSpecialCondition);
        }

        [HttpPut("{specialConditionId}")]
        public async Task<IActionResult> UpdateSpecialCondition(int specialConditionId, [FromBody] UpdateSpecialConditionDto specialConditionDto)
        {
            await _specialConditionService.UpdateSpecialConditionAsync(specialConditionId, specialConditionDto);
            return NoContent();
        }

        [HttpDelete("{specialConditionId}")]
        public async Task<IActionResult> DeleteSpecialCondition(int specialConditionId)
        {
            await _specialConditionService.DeleteSpecialConditionAsync(specialConditionId);
            return NoContent();
        }
    }
}
