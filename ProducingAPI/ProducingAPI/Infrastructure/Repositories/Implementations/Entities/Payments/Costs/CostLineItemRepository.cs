using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments.Costs;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Payments.Costs
{
    public class CostLineItemRepository(ApplicationDbContext context) : BaseRepository<CostLineItem>(context), ICostLineItemRepository
    {
        //Additional
        public async Task<List<CostLineItem>> GetByCostIdAsync(int costId)
        {
            return await _context.CostLineItems
                .Where(cli => cli.CostId == costId)
                .ToListAsync();
        }
    }
}
