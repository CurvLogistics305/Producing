using ProducingAPI.Core.Domain.Entities.BusinessEntity.Loads;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities
{
    public class LoadRepository(ApplicationDbContext context) : BaseRepository<Load>(context), ILoadRepository
    {
    }
}