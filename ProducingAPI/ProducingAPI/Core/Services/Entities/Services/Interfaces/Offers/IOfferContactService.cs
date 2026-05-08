using ProducingAPI.Core.Domain.DTOs.Entities.Offer.OfferContact;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Offers
{
    public interface IOfferContactService
    {
        Task<List<GetOfferContactDto>> GetAllOfferContactsAsync();
        Task<GetOfferContactDto> GetOfferContactByIdAsync(int offerContactId);
        Task<int> CreateOfferContactAsync(CreateOfferContactDto offerContactDto);
        Task UpdateOfferContactAsync(int offerContactId, UpdateOfferContactDto offerContactDto);
        Task DeleteOfferContactAsync(int offerContactId);
    }
}
