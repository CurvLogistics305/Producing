using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Payments.Costs
{
    public interface ICostLineItemRepository : IBaseRepository<CostLineItem>
    {
        //Additional
        Task<List<CostLineItem>> GetByCostIdAsync(int costId);
    }
}
