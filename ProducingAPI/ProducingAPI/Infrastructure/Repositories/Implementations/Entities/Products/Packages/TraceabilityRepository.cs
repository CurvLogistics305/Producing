using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Packages;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products.Packages
{
    public class TraceabilityRepository(ApplicationDbContext context) : BaseRepository<Traceability>(context), ITraceabilityRepository
    {
    }
}
