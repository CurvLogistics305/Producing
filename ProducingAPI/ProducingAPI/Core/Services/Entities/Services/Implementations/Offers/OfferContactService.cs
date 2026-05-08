using ProducingAPI.Core.Domain.DTOs.Entities.Offer.OfferContact;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Offers
{
    public class OfferContactService(IOfferContactRepository offerContactRepository, IContactInfoService contactInfoService) : IOfferContactService
    {
        private readonly IOfferContactRepository _offerContactRepository = offerContactRepository;
        private readonly IContactInfoService _contactInfoService = contactInfoService;

        public async Task<GetOfferContactDto> GetOfferContactByIdAsync(int offerContactId)
        {
            var offerContact = await _offerContactRepository.GetByIdAsync(offerContactId) ??
                throw new Exception("OfferContact not found");

            return new GetOfferContactDto
            {
                OfferContactId = offerContact.OfferContactId,
                Name = offerContact.Name,
                ContactInfoId = offerContact.ContactInfoId
            };
        }

        public async Task<List<GetOfferContactDto>> GetAllOfferContactsAsync()
        {
            var offerContacts = await _offerContactRepository.GetAllAsync();

            return offerContacts.Select(oc => new GetOfferContactDto
            {
                OfferContactId = oc.OfferContactId,
                Name = oc.Name,
                ContactInfoId = oc.ContactInfoId
            }).ToList();
        }

        public async Task<int> CreateOfferContactAsync(CreateOfferContactDto offerContactDto)
        {
            _ = await _contactInfoService.GetContactInfoByIdAsync(offerContactDto.ContactInfoId) ??
                throw new Exception("ContactInfo not found");

            var offerContact = new OfferContact
            {
                Name = offerContactDto.Name,
                ContactInfoId = offerContactDto.ContactInfoId
            };

            await _offerContactRepository.AddAsync(offerContact);

            return offerContact.OfferContactId;
        }

        public async Task UpdateOfferContactAsync(int offerContactId, UpdateOfferContactDto offerContactDto)
        {
            var offerContact = await _offerContactRepository.GetByIdAsync(offerContactId) ??
                throw new Exception("OfferContact not found");

            _ = await _contactInfoService.GetContactInfoByIdAsync(offerContactDto.ContactInfoId) ??
                throw new Exception("ContactInfo not found");

            offerContact.Name = offerContactDto.Name;
            offerContact.ContactInfoId = offerContactDto.ContactInfoId;

            await _offerContactRepository.UpdateAsync(offerContact);
        }

        public async Task DeleteOfferContactAsync(int offerContactId)
        {
            await _offerContactRepository.DeleteAsync(offerContactId);
        }
    }
}
