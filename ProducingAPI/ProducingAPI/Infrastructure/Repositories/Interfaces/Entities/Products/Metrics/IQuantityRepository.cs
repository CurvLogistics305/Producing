using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Metrics
{
    public interface IQuantityRepository : IBaseRepository<Quantity>
    {
        // Additional methods specific to Quantity can be added here
    }
}
