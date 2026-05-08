using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactOwner;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.ContactInfo;

namespace ProducingAPI.Core.Services.Entities.Implementations.ContactInfo
{
    public class ContactOwnerService(IContactOwnerRepository contactOwnerRepository) : IContactOwnerService
    {
        private readonly IContactOwnerRepository _contactOwnerRepository = contactOwnerRepository;

        public async Task<ContactOwner> GetContactOwnerByIdAsync(int contactOwnerId)
        {
            return await _contactOwnerRepository.GetContactOwnerByIdAsync(contactOwnerId);
        }

        public async Task CreateContactOwnerAsync(CreateContactOwnerDto contactOwnerDto)
        {
            var contactOwner = new ContactOwner
            {
                Name = contactOwnerDto.Name,
                ContactInfoId = contactOwnerDto.ContactInfoId
            };

            await _contactOwnerRepository.AddAsync(contactOwner);
        }

        public async Task UpdateContactOwnerAsync(int contactOwnerId, UpdateContactOwnerDto contactOwnerDto)
        {
            var contactOwner = await _contactOwnerRepository.GetByIdAsync(contactOwnerId);
            if (contactOwner != null)
            {
                contactOwner.Name = contactOwnerDto.Name;
                contactOwner.ContactInfoId = contactOwnerDto.ContactInfoId;

                await _contactOwnerRepository.UpdateAsync(contactOwner);
            }
        }

        public async Task DeleteContactOwnerAsync(int contactOwnerId)
        {
            await _contactOwnerRepository.DeleteAsync(contactOwnerId);
        }
    }
}
