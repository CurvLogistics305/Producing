using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactOwner;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;

namespace ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo
{
    public interface IContactOwnerService
    {
        Task<ContactOwner> GetContactOwnerByIdAsync(int contactOwnerId);
        Task CreateContactOwnerAsync(CreateContactOwnerDto contactOwnerDto);
        Task UpdateContactOwnerAsync(int contactOwnerId, UpdateContactOwnerDto contactOwnerDto);
        Task DeleteContactOwnerAsync(int contactOwnerId);
    }
}
