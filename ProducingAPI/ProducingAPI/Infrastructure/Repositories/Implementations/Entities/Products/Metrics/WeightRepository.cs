using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Metrics;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Metrics
{
    public class WeightRepository(ApplicationDbContext context) : BaseRepository<Weight>(context), IWeightRepository
    {

        // Additional methods specific to Weight can be implemented here
    }
}
