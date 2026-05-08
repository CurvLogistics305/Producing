using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Temperatures;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Temperatures
{
    public class TemperatureRepository(ApplicationDbContext context) : BaseRepository<Temperature>(context), ITemperatureRepository
    {
    }
}
