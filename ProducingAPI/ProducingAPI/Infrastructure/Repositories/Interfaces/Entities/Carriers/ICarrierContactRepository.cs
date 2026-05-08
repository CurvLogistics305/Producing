using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Carriers
{
    public interface ICarrierContactRepository : IBaseRepository<CarrierContact>
    {
        Task<List<CarrierContact>> GetByCarrierIdAsync(int carrierId);
    }
}
