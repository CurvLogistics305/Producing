using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Generic;

namespace ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo
{
    public interface IContactOwnerRepository : IBaseRepository<ContactOwner>
    {
        Task<ContactOwner> GetContactOwnerByIdAsync(int contactOwnerId);
    }
}
