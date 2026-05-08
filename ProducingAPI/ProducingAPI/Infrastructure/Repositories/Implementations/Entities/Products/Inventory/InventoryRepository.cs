using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Inventory;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using InventoryEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory.Inventory;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Inventory
{
    public class InventoryRepository(ApplicationDbContext context) : BaseRepository<InventoryEntity>(context), IInventoryRepository
    {
    }
}
