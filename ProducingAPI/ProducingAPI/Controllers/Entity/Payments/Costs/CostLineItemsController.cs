using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Costs.CostLineItem;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments.Costs;

namespace ProducingAPI.Controllers.Entity.Payments.Costs
{
    [Route("api/[controller]")]
    [ApiController]
    public class CostLineItemsController(ICostLineItemService costLineItemService) : ControllerBase
    {
        private readonly ICostLineItemService _costLineItemService = costLineItemService;

        // GET: api/CostLineItems/{costLineItemId}
        [HttpGet("{costLineItemId}")]
        public async Task<IActionResult> GetCostLineItemById(int costLineItemId)
        {
            var costLineItem = await _costLineItemService.GetCostLineItemByIdAsync(costLineItemId);

            if (costLineItem == null)
                return NotFound();

            return Ok(costLineItem);
        }

        // GET: api/CostLineItems
        [HttpGet]
        public async Task<IActionResult> GetAllCostLineItems()
        {
            var costLineItems = await _costLineItemService.GetAllCostLineItemsAsync();
            return Ok(costLineItems);
        }

        // POST: api/CostLineItems
        [HttpPost]
        public async Task<IActionResult> CreateCostLineItem([FromBody] CreateCostLineItemDto costLineItemDto)
        {
            var createdCostLineItemId = await _costLineItemService.CreateCostLineItemAsync(costLineItemDto);
            //return CreatedAtAction(nameof(GetCostLineItemById), new { createdCostLineItemId }, costLineItemDto);
            return CreatedAtAction(nameof(GetCostLineItemById), new { costLineItemId = createdCostLineItemId }, createdCostLineItemId);
        }

        // PUT: api/CostLineItems/{costLineItemId}
        [HttpPut("{costLineItemId}")]
        public async Task<IActionResult> UpdateCostLineItem(int costLineItemId, [FromBody] UpdateCostLineItemDto costLineItemDto)
        {
            await _costLineItemService.UpdateCostLineItemAsync(costLineItemId, costLineItemDto);
            return NoContent();
        }

        // DELETE: api/CostLineItems/{costLineItemId}
        [HttpDelete("{costLineItemId}")]
        public async Task<IActionResult> DeleteCostLineItem(int costLineItemId)
        {
            await _costLineItemService.DeleteCostLineItemAsync(costLineItemId);
            return NoContent();
        }

        // GET: api/CostLineItems/by-cost/{costId}
        [HttpGet("by-cost/{costId}")]
        public async Task<IActionResult> GetCostLineItemsByCostId(int costId)
        {
            var costLineItems = await _costLineItemService.GetCostLineItemsByCostIdAsync(costId);

            return Ok(costLineItems ?? []);
        }
    }
}
//Additional
//[HttpPost("batch/costlineitems")]
//public async Task<IActionResult> GetCostLineItemsByCostIds([FromBody] List<int> costIds)
//{
//    var costLineItems = await _costLineItemService.GetCostLineItemIdsByCostIdAsync(costIds);
//    return Ok(costLineItems);
//}