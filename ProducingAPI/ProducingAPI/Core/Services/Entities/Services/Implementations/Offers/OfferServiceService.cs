using ProducingAPI.Core.Domain.DTOs.Entities.Offer.OfferService;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Offers
{
    public class OfferServiceService(IOfferServiceRepository offerServiceRepository) : IOfferServiceService
    {
        private readonly IOfferServiceRepository _offerServiceRepository = offerServiceRepository;

        public async Task<GetOfferServiceDto> GetOfferServiceByIdAsync(int serviceId)
        {
            var offerService = await _offerServiceRepository.GetByIdAsync(serviceId) ??
                throw new Exception("OfferService not found");

            return new GetOfferServiceDto
            {
                ServiceId = offerService.ServiceId,
                Key = offerService.Key,
                Value = offerService.Value
            };
        }

        public async Task<List<GetOfferServiceDto>> GetAllOfferServicesAsync()
        {
            var offerServices = await _offerServiceRepository.GetAllAsync();

            return offerServices.Select(os => new GetOfferServiceDto
            {
                ServiceId = os.ServiceId,
                Key = os.Key,
                Value = os.Value
            }).ToList();
        }

        public async Task<int> CreateOfferServiceAsync(CreateOfferServiceDto offerServiceDto)
        {
            var offerService = new ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.OfferService
            {
                Key = offerServiceDto.Key,
                Value = offerServiceDto.Value
            };

            await _offerServiceRepository.AddAsync(offerService);

            return offerService.ServiceId;
        }

        public async Task UpdateOfferServiceAsync(int serviceId, UpdateOfferServiceDto offerServiceDto)
        {
            var offerService = await _offerServiceRepository.GetByIdAsync(serviceId) ??
                throw new Exception("OfferService not found");

            offerService.Key = offerServiceDto.Key;
            offerService.Value = offerServiceDto.Value;

            await _offerServiceRepository.UpdateAsync(offerService);
        }

        public async Task DeleteOfferServiceAsync(int serviceId)
        {
            await _offerServiceRepository.DeleteAsync(serviceId);
        }
    }
}
