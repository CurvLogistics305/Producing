using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Inventory;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Inventory
{
    public class HoldCodeRepository(ApplicationDbContext context) : BaseRepository<HoldCode>(context), IHoldCodeRepository
    {
    }
}
