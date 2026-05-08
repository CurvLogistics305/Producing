using Microsoft.AspNetCore.Mvc;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;

namespace ProducingAPI.Controllers.Entity.Products.Inventory
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoriesController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoriesController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet("{inventoryId}")]
        public async Task<IActionResult> GetInventoryById(int inventoryId)
        {
            var inventory = await _inventoryService.GetInventoryByIdAsync(inventoryId);

            if (inventory == null)
                return NotFound();

            return Ok(inventory);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInventories()
        {
            var inventories = await _inventoryService.GetAllInventoriesAsync();
            return Ok(inventories);
        }

        [HttpPost]
        public async Task<IActionResult> CreateInventory([FromBody] CreateInventoryDto inventoryDto)
        {
            var createdInventoryId = await _inventoryService.CreateInventoryAsync(inventoryDto);
            return CreatedAtAction(nameof(GetInventoryById), new { inventoryId = createdInventoryId }, inventoryDto);
        }

        [HttpPut("{inventoryId}")]
        public async Task<IActionResult> UpdateInventory(int inventoryId, [FromBody] UpdateInventoryDto inventoryDto)
        {
            await _inventoryService.UpdateInventoryAsync(inventoryId, inventoryDto);
            return NoContent();
        }

        [HttpDelete("{inventoryId}")]
        public async Task<IActionResult> DeleteInventory(int inventoryId)
        {
            await _inventoryService.DeleteInventoryAsync(inventoryId);
            return NoContent();
        }
    }
}
