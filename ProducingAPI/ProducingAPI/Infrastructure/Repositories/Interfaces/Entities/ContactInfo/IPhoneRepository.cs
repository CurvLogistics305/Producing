using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo
{
    public interface IPhoneRepository : IBaseRepository<Phone>
    {
        Task<List<Phone>> GetPhonesByContactInfoIdAsync(int contactInfoId);

        Task<List<Phone>> GetPhonesByCustomerIdAsync(int customerId);
        Task<List<Phone>> GetPhonesByCarrierIdAsync(int carrierId);
    }
}
