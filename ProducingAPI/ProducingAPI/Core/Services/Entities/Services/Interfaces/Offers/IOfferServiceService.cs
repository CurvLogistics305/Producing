using ProducingAPI.Core.Domain.DTOs.Entities.Offer.OfferService;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Offers
{
    public interface IOfferServiceService
    {
        Task<List<GetOfferServiceDto>> GetAllOfferServicesAsync();
        Task<GetOfferServiceDto> GetOfferServiceByIdAsync(int serviceId);
        Task<int> CreateOfferServiceAsync(CreateOfferServiceDto offerServiceDto);
        Task UpdateOfferServiceAsync(int serviceId, UpdateOfferServiceDto offerServiceDto);
        Task DeleteOfferServiceAsync(int serviceId);
    }
}
