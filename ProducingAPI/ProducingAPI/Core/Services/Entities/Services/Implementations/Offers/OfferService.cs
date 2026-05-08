using ProducingAPI.Core.Domain.DTOs.Entities.Offer;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;
using ProducingAPI.Core.Services.Entities.Interfaces.Accounts;
using ProducingAPI.Core.Services.Entities.Interfaces.Offers;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Offers;

namespace ProducingAPI.Core.Services.Entities.Implementations.Offers
{
    public class OfferService(
            IOfferRepository offerRepository,
            IAccountDetailService accountDetailService,
            IUserService userService,
            IOriginService originService,
            IDestinationService destinationService) : IOfferService
    {
        //NOTE: me shum gjase ki mi shti do servise me ti fetch qeto related data based on Id
        private readonly IOfferRepository _offerRepository = offerRepository;
        private readonly IAccountDetailService _accountDetailService = accountDetailService;
        private readonly IUserService _userService = userService;
        private readonly IOriginService _originService = originService;
        private readonly IDestinationService _destinationService = destinationService;

        public async Task<GetOfferDto> GetOfferByIdAsync(int offerId)
        {
            var offer = await _offerRepository.GetByIdAsync(offerId) ?? throw new Exception("Offer not found");

            // Map entity to DTO
            return new GetOfferDto
            {
                OfferId = offer.OfferId,
                CustomId = offer.CustomId,
                OfferType = offer.OfferType,
                CreatedOn = offer.CreatedOn,
                LastUpdatedOn = offer.LastUpdatedOn,
                RespondedDate = offer.RespondedDate,
                NumberOfVisits = offer.NumberOfVisits,
                Uncounterable = offer.Uncounterable,
                Hod = offer.Hod,
                CreatedBy = offer.CreatedBy,
                AccountDetailId = offer.AccountDetailId,
                OriginId = offer.OriginId,
                DestinationId = offer.DestinationId,
                PickUpDateId = offer.PickUpDateId,
                DeliveryDateId = offer.DeliveryDateId,
                TransportationId = offer.TransportationId,
                CurrencyId = offer.CurrencyId,
                ExpiryDate = offer.ExpiryDate,
                WithdrawalId = offer.WithdrawalId,
                RejectionId = offer.RejectionId,
                CommentId = offer.CommentId,
                RequestSourceType = offer.RequestSourceType,
                SourceRoutingGuideId = offer.SourceRoutingGuideId,
                RoutingGuideCustomId = offer.RoutingGuideCustomId,
                RoutingGuideName = offer.RoutingGuideName,
                TagIds = offer.Tags.Select(t => t.TagId).ToList(),
                QuoteIds = offer.Quotes.Select(q => q.QuoteId).ToList(),
                EquipmentIds = offer.Equipments.Select(e => e.EquipmentId).ToList(),
                OfferServiceIds = offer.OfferServices.Select(os => os.ServiceId).ToList(),
                ShipLocationIds = offer.ShipLocations.Select(sl => sl.LocationId).ToList(),
                CustomerOrderIds = offer.CustomerOrders.Select(co => co.OrderId).ToList()
            };
        }

        public async Task<List<GetOfferDto>> GetAllOffersAsync()
        {
            var offers = await _offerRepository.GetAllAsync();

            // Map entities to DTOs
            return offers.Select(offer => new GetOfferDto
            {
                OfferId = offer.OfferId,
                CustomId = offer.CustomId,
                OfferType = offer.OfferType,
                CreatedOn = offer.CreatedOn,
                LastUpdatedOn = offer.LastUpdatedOn,
                RespondedDate = offer.RespondedDate,
                NumberOfVisits = offer.NumberOfVisits,
                Uncounterable = offer.Uncounterable,
                Hod = offer.Hod,
                CreatedBy = offer.CreatedBy,
                AccountDetailId = offer.AccountDetailId,
                OriginId = offer.OriginId,
                DestinationId = offer.DestinationId,
                PickUpDateId = offer.PickUpDateId,
                DeliveryDateId = offer.DeliveryDateId,
                TransportationId = offer.TransportationId,
                CurrencyId = offer.CurrencyId,
                ExpiryDate = offer.ExpiryDate,
                WithdrawalId = offer.WithdrawalId,
                RejectionId = offer.RejectionId,
                CommentId = offer.CommentId,
                RequestSourceType = offer.RequestSourceType,
                SourceRoutingGuideId = offer.SourceRoutingGuideId,
                RoutingGuideCustomId = offer.RoutingGuideCustomId,
                RoutingGuideName = offer.RoutingGuideName,
                TagIds = offer.Tags.Select(t => t.TagId).ToList(),
                QuoteIds = offer.Quotes.Select(q => q.QuoteId).ToList(),
                EquipmentIds = offer.Equipments.Select(e => e.EquipmentId).ToList(),
                OfferServiceIds = offer.OfferServices.Select(os => os.ServiceId).ToList(),
                ShipLocationIds = offer.ShipLocations.Select(sl => sl.LocationId).ToList(),
                CustomerOrderIds = offer.CustomerOrders.Select(co => co.OrderId).ToList()
            }).ToList();
        }

        public async Task<int> CreateOfferAsync(CreateOfferDto offerDto)
        {
            // Validate related entities
            _ = await _accountDetailService.GetAccountDetailByIdAsync(offerDto.AccountDetailId) ?? throw new Exception("Account Detail not found");
            _ = await _userService.GetUserByIdAsync(offerDto.CreatedBy) ?? throw new Exception("User not found");
            _ = await _originService.GetOriginByIdAsync(offerDto.OriginId) ?? throw new Exception("Origin not found");
            _ = await _destinationService.GetDestinationByIdAsync(offerDto.DestinationId) ?? throw new Exception("Destination not found");

            var offer = new Offer
            {
                CustomId = offerDto.CustomId,
                OfferType = offerDto.OfferType,
                CreatedOn = offerDto.CreatedOn,
                LastUpdatedOn = offerDto.LastUpdatedOn,
                RespondedDate = offerDto.RespondedDate,
                NumberOfVisits = offerDto.NumberOfVisits,
                Uncounterable = offerDto.Uncounterable,
                Hod = offerDto.Hod,
                CreatedBy = offerDto.CreatedBy,
                AccountDetailId = offerDto.AccountDetailId,
                OriginId = offerDto.OriginId,
                DestinationId = offerDto.DestinationId,
                PickUpDateId = offerDto.PickUpDateId,
                DeliveryDateId = offerDto.DeliveryDateId,
                TransportationId = offerDto.TransportationId,
                CurrencyId = offerDto.CurrencyId,
                ExpiryDate = offerDto.ExpiryDate,
                WithdrawalId = offerDto.WithdrawalId,
                RejectionId = offerDto.RejectionId,
                CommentId = offerDto.CommentId,
                RequestSourceType = offerDto.RequestSourceType,
                SourceRoutingGuideId = offerDto.SourceRoutingGuideId,
                RoutingGuideCustomId = offerDto.RoutingGuideCustomId,
                RoutingGuideName = offerDto.RoutingGuideName
            };

            await _offerRepository.AddAsync(offer);
            return offer.OfferId;
        }

        public async Task UpdateOfferAsync(int offerId, UpdateOfferDto offerDto)
        {
            var offer = await _offerRepository.GetByIdAsync(offerId) ?? throw new Exception("Offer not found");

            // Validate related entities
            _ = await _accountDetailService.GetAccountDetailByIdAsync(offerDto.AccountDetailId) ?? throw new Exception("Account Detail not found");
            _ = await _userService.GetUserByIdAsync(offerDto.CreatedBy) ?? throw new Exception("User not found");
            _ = await _originService.GetOriginByIdAsync(offerDto.OriginId) ?? throw new Exception("Origin not found");
            _ = await _destinationService.GetDestinationByIdAsync(offerDto.DestinationId) ?? throw new Exception("Destination not found");

            // Update fields
            offer.CustomId = offerDto.CustomId;
            offer.OfferType = offerDto.OfferType;
            offer.LastUpdatedOn = offerDto.LastUpdatedOn;
            offer.RespondedDate = offerDto.RespondedDate;
            offer.NumberOfVisits = offerDto.NumberOfVisits;
            offer.Uncounterable = offerDto.Uncounterable;
            offer.Hod = offerDto.Hod;
            offer.AccountDetailId = offerDto.AccountDetailId;
            offer.OriginId = offerDto.OriginId;
            offer.DestinationId = offerDto.DestinationId;
            offer.PickUpDateId = offerDto.PickUpDateId;
            offer.DeliveryDateId = offerDto.DeliveryDateId;
            offer.TransportationId = offerDto.TransportationId;
            offer.CurrencyId = offerDto.CurrencyId;
            offer.ExpiryDate = offerDto.ExpiryDate;
            offer.WithdrawalId = offerDto.WithdrawalId;
            offer.RejectionId = offerDto.RejectionId;
            offer.CommentId = offerDto.CommentId;

            await _offerRepository.UpdateAsync(offer);
        }

        public async Task DeleteOfferAsync(int offerId)
        {
            await _offerRepository.DeleteAsync(offerId);
        }
    }
}
