using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory
{
    public interface IInventoryService
    {
        Task<int> CreateInventoryAsync(CreateInventoryDto inventoryDto);
        Task DeleteInventoryAsync(int inventoryId);
        Task<List<GetInventoryDto>> GetAllInventoriesAsync();
        Task<GetInventoryDto> GetInventoryByIdAsync(int inventoryId);
        Task UpdateInventoryAsync(int inventoryId, UpdateInventoryDto inventoryDto);
    }
}
