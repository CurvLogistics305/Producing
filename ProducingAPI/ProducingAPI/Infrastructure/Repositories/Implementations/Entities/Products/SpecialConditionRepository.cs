using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Products
{
    public class SpecialConditionRepository(ApplicationDbContext context) : BaseRepository<SpecialCondition>(context), ISpecialConditionRepository
    {
    }
}
