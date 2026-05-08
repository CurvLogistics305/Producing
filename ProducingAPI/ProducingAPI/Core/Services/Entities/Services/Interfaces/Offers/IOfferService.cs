using ProducingAPI.Core.Domain.DTOs.Entities.Offer;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Offers
{
    public interface IOfferService
    {
        Task<List<GetOfferDto>> GetAllOffersAsync();
        Task<GetOfferDto> GetOfferByIdAsync(int offerId);
        Task<int> CreateOfferAsync(CreateOfferDto offerDto);
        Task UpdateOfferAsync(int offerId, UpdateOfferDto offerDto);
        Task DeleteOfferAsync(int offerId);
    }
}
