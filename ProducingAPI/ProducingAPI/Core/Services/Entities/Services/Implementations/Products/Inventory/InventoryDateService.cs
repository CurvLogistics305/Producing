using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.InventoryDate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Inventory;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Inventory
{
    public class InventoryDateService(IInventoryDateRepository inventoryDateRepository, IInventoryService inventoryService) : IInventoryDateService
    {
        private readonly IInventoryDateRepository _inventoryDateRepository = inventoryDateRepository;
        private readonly IInventoryService _inventoryService = inventoryService;

        public async Task<GetInventoryDateDto> GetInventoryDateByIdAsync(int inventoryDateId)
        {
            var inventoryDate = await _inventoryDateRepository.GetByIdAsync(inventoryDateId);

            return inventoryDate == null
                ? throw new Exception("InventoryDate not found")
                : new GetInventoryDateDto
                {
                    InventoryDateId = inventoryDate.InventoryDateId,
                    Type = inventoryDate.Type,
                    Value = inventoryDate.Value,
                    Deleted = inventoryDate.Deleted
                };
        }

        public async Task<List<GetInventoryDateDto>> GetAllInventoryDatesAsync()
        {
            var inventoryDates = await _inventoryDateRepository.GetAllAsync();

            return inventoryDates.Select(id => new GetInventoryDateDto
            {
                InventoryDateId = id.InventoryDateId,
                Type = id.Type,
                Value = id.Value,
                Deleted = id.Deleted
            }).ToList();
        }

        public async Task<int> CreateInventoryDateAsync(CreateInventoryDateDto inventoryDateDto)
        {
            // Validate the related Inventory using the Inventory service
            _ = await _inventoryService.GetInventoryByIdAsync(inventoryDateDto.InventoryId) ??
                throw new Exception("Inventory not found");

            var inventoryDate = new InventoryDate
            {
                Type = inventoryDateDto.Type,
                Value = inventoryDateDto.Value,
                Deleted = false,
                InventoryId = inventoryDateDto.InventoryId // Assign InventoryId
            };

            await _inventoryDateRepository.AddAsync(inventoryDate);

            return inventoryDate.InventoryDateId;
        }

        public async Task UpdateInventoryDateAsync(int inventoryDateId, UpdateInventoryDateDto inventoryDateDto)
        {
            var inventoryDate = await _inventoryDateRepository.GetByIdAsync(inventoryDateId)
                ?? throw new Exception("InventoryDate not found");

            if (inventoryDateDto.InventoryId != 0) // Check if update to InventoryId is provided
            {
                var inventory = await _inventoryService.GetInventoryByIdAsync(inventoryDateDto.InventoryId) ??
                    throw new Exception("Inventory not found");

                inventoryDate.InventoryId = inventoryDateDto.InventoryId;
            }

            inventoryDate.Type = inventoryDateDto.Type;
            inventoryDate.Value = inventoryDateDto.Value;
            inventoryDate.Deleted = inventoryDateDto.Deleted;

            await _inventoryDateRepository.UpdateAsync(inventoryDate);
        }

        public async Task DeleteInventoryDateAsync(int inventoryDateId)
        {
            await _inventoryDateRepository.DeleteAsync(inventoryDateId);
        }
    }
}
