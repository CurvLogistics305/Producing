using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;
using InventoryEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory.Inventory;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Inventory
{
    public interface IInventoryRepository : IBaseRepository<InventoryEntity>
    {
    }
}
