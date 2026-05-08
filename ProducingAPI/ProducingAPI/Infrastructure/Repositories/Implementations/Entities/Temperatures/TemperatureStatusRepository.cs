using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Temperatures;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Temperatures
{
    public class TemperatureStatusRepository(ApplicationDbContext context) : BaseRepository<TemperatureStatus>(context), ITemperatureStatusRepository
    {
    }
}
