using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Detination;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class DestinationService(
            IDestinationRepository destinationRepository,
            ILastFreeDayService lastFreeDayService,
            IShipmentStartDateService shipmentStartDateService,
            IAddressService addressService) : IDestinationService
    {
        private readonly IDestinationRepository _destinationRepository = destinationRepository;
        private readonly ILastFreeDayService _lastFreeDayService = lastFreeDayService;
        private readonly IShipmentStartDateService _shipmentStartDateService = shipmentStartDateService;
        private readonly IAddressService _addressService = addressService;

        public async Task<GetDestinationDto> GetDestinationByIdAsync(int destinationId)
        {
            var destination = await _destinationRepository.GetByIdAsync(destinationId);

            return destination == null
                ? throw new Exception("Destination not found")
                : new GetDestinationDto
                {
                    DestinationId = destination.DestinationId,
                    Name = destination.Name,
                    Location = destination.Location,
                    TimeZone = destination.TimeZone,
                    LastFreeDayId = destination.LastFreeDayId,
                    ShipmentDateId = destination.ShipmentDateId, // ETA
                    AddressId = destination.AddressId
                };
        }

        public async Task<List<GetDestinationDto>> GetAllDestinationsAsync()
        {
            var destinations = await _destinationRepository.GetAllAsync();

            return [.. destinations.Select(d => new GetDestinationDto
            {
                DestinationId = d.DestinationId,
                Name = d.Name,
                Location = d.Location,
                TimeZone = d.TimeZone,
                LastFreeDayId = d.LastFreeDayId,
                ShipmentDateId = d.ShipmentDateId, // ETA
                AddressId = d.AddressId
            })];
        }

        public async Task<int> CreateDestinationAsync(CreateDestinationDto destinationDto)
        {
            var lastFreeDay = await _lastFreeDayService.GetLastFreeDayByIdAsync(destinationDto.LastFreeDayId);
            var eta = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(destinationDto.ShipmentDateId);
            var address = await _addressService.GetAddressByIdAsync(destinationDto.AddressId);

            if (lastFreeDay == null || eta == null || address == null)
                throw new Exception("Related entity not found");

            var destination = new Destination
            {
                Name = destinationDto.Name,
                Location = destinationDto.Location,
                TimeZone = destinationDto.TimeZone,
                LastFreeDayId = destinationDto.LastFreeDayId,
                ShipmentDateId = destinationDto.ShipmentDateId,
                AddressId = destinationDto.AddressId
            };

            await _destinationRepository.AddAsync(destination);

            return destination.DestinationId;
        }

        public async Task UpdateDestinationAsync(int destinationId, UpdateDestinationDto destinationDto)
        {
            var destination = await _destinationRepository.GetByIdAsync(destinationId) ??
                throw new Exception("Destination not found");

            var lastFreeDay = await _lastFreeDayService.GetLastFreeDayByIdAsync(destinationDto.LastFreeDayId);
            var eta = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(destinationDto.ShipmentDateId);
            var address = await _addressService.GetAddressByIdAsync(destinationDto.AddressId);

            if (lastFreeDay == null || eta == null || address == null)
                throw new Exception("Related entity not found");

            destination.Name = destinationDto.Name;
            destination.Location = destinationDto.Location;
            destination.TimeZone = destinationDto.TimeZone;
            destination.LastFreeDayId = destinationDto.LastFreeDayId;
            destination.ShipmentDateId = destinationDto.ShipmentDateId;
            destination.AddressId = destinationDto.AddressId;

            await _destinationRepository.UpdateAsync(destination);
        }

        public async Task DeleteDestinationAsync(int destinationId)
        {
            await _destinationRepository.DeleteAsync(destinationId);
        }
    }
}
