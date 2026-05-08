using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.InventoryDate;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;

namespace ProducingAPI.Controllers.Entity.Products.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryDatesController : ControllerBase
    {
        private readonly IInventoryDateService _inventoryDateService;

        public InventoryDatesController(IInventoryDateService inventoryDateService)
        {
            _inventoryDateService = inventoryDateService;
        }

        [HttpGet("{inventoryDateId}")]
        public async Task<IActionResult> GetInventoryDateById(int inventoryDateId)
        {
            var inventoryDate = await _inventoryDateService.GetInventoryDateByIdAsync(inventoryDateId);

            if (inventoryDate == null)
                return NotFound();

            return Ok(inventoryDate);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInventoryDates()
        {
            var inventoryDates = await _inventoryDateService.GetAllInventoryDatesAsync();
            return Ok(inventoryDates);
        }

        [HttpPost]
        public async Task<IActionResult> CreateInventoryDate([FromBody] CreateInventoryDateDto inventoryDateDto)
        {
            var createdInventoryDateId = await _inventoryDateService.CreateInventoryDateAsync(inventoryDateDto);
            return CreatedAtAction(nameof(GetInventoryDateById), new { inventoryDateId = createdInventoryDateId }, inventoryDateDto);
        }

        [HttpPut("{inventoryDateId}")]
        public async Task<IActionResult> UpdateInventoryDate(int inventoryDateId, [FromBody] UpdateInventoryDateDto inventoryDateDto)
        {
            await _inventoryDateService.UpdateInventoryDateAsync(inventoryDateId, inventoryDateDto);
            return NoContent();
        }

        [HttpDelete("{inventoryDateId}")]
        public async Task<IActionResult> DeleteInventoryDate(int inventoryDateId)
        {
            await _inventoryDateService.DeleteInventoryDateAsync(inventoryDateId);
            return NoContent();
        }
    }
}
