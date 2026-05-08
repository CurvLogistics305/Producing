using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Temperatures
{
    public interface ITemperatureStatusRepository : IBaseRepository<TemperatureStatus>
    {
        // Additional methods specific to TemperatureStatus can be added here
    }

}
