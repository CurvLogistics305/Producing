using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Costs;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments.Costs;

namespace ProducingAPI.Controllers.Entity.Payments.Costs
{
    [Route("api/[controller]")]
    [ApiController]
    public class CostsController(ICostService costService) : ControllerBase
    {
        private readonly ICostService _costService = costService;

        // GET: api/Costs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetCostDto>>> GetCosts()
        {
            var costs = await _costService.GetAllCostsAsync();
            return Ok(costs);
        }

        // GET: api/Costs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GetCostDto>> GetCost(int id)
        {
            var costDto = await _costService.GetCostByIdAsync(id);

            if (costDto == null)
                return NotFound();

            return Ok(costDto);
        }

        // POST: api/Costs
        [HttpPost]
        public async Task<IActionResult> PostCost([FromBody] CreateCostDto costDto)
        {
            var createdCostId = await _costService.CreateCostAsync(costDto);
            var createdCost = await _costService.GetCostByIdAsync(createdCostId);

            return CreatedAtAction(nameof(GetCost), new { id = createdCostId }, createdCost);
        }

        // PUT: api/Costs/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCost(int id, [FromBody] UpdateCostDto costDto)
        {
            await _costService.UpdateCostAsync(id, costDto);
            return NoContent();
        }

        // DELETE: api/Costs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCost(int id)
        {
            await _costService.DeleteCostAsync(id);
            return NoContent();
        }
    }
}
