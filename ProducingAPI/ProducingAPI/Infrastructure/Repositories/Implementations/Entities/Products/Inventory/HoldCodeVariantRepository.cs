using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Inventory;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Inventory
{
    public class HoldCodeVariantRepository(ApplicationDbContext context) : BaseRepository<HoldCodeVariant>(context), IHoldCodeVariantRepository
    {
    }
}
