using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.InventoryDate;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory
{
    public interface IInventoryDateService
    {
        Task<int> CreateInventoryDateAsync(CreateInventoryDateDto inventoryDateDto);
        Task DeleteInventoryDateAsync(int inventoryDateId);
        Task<List<GetInventoryDateDto>> GetAllInventoryDatesAsync();
        Task<GetInventoryDateDto> GetInventoryDateByIdAsync(int inventoryDateId);
        Task UpdateInventoryDateAsync(int inventoryDateId, UpdateInventoryDateDto inventoryDateDto);
    }
}
