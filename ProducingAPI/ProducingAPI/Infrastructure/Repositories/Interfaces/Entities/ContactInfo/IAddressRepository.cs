using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo
{
    public interface IAddressRepository : IBaseRepository<Address>
    {
        Task<List<Address>> GetAddressesByContactInfoIdAsync(int contactInfoId);

        Task<List<Address>> GetAddressesByCustomerIdAsync(int customerId);
        Task<List<Address>> GetAddressesByCarrierIdAsync(int carrierId);
    }
}
