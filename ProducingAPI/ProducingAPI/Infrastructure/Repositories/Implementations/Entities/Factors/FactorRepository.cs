using ProducingAPI.Core.Domain.Entities.BusinessEntity.Factors;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Factors;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Factors
{
    public class FactorRepository(ApplicationDbContext context) : BaseRepository<Factor>(context), IFactorRepository
    {
    }
}
