using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo
{
    public interface IEmailRepository : IBaseRepository<Email>
    {
        Task<List<Email>> GetEmailsByContactInfoIdAsync(int contactInfoId);

        Task<List<Email>> GetEmailsByCustomerIdAsync(int customerId);
        Task<List<Email>> GetEmailsByCarrierIdAsync(int carrierId);
    }
}
