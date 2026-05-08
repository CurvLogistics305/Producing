using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries.DeliveryLocations;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Deliveries;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Deliveries;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Deliveries
{
    public class DeliveryLocationService(IDeliveryLocationRepository deliveryLocationRepository,
        ILocationService locationService) : IDeliveryLocationService
    {
        private readonly IDeliveryLocationRepository _deliveryLocationRepository = deliveryLocationRepository;
        private readonly ILocationService _locationService = locationService;

        public async Task<GetDeliveryLocationDto> GetDeliveryLocationByIdAsync(int deliveryLocationId)
        {
            var deliveryLocation = await _deliveryLocationRepository.GetByIdAsync(deliveryLocationId);
            return deliveryLocation == null
                ? throw new Exception("DeliveryLocation not found")
                : new GetDeliveryLocationDto
                {
                    DeliveryLocationId = deliveryLocation.DeliveryLocationId,
                    GlobalShipLocationId = deliveryLocation.GlobalShipLocationId,
                    Name = deliveryLocation.Name,
                    LocationId = deliveryLocation.LocationId,
                    ProductDeliveryLocationIds = deliveryLocation.ProductDeliveryLocations.Select(pdl => pdl.DeliveryLocationId).ToArray()
                    //Location = new GetLocationDto
                    //{
                    //    LocationId = deliveryLocation.Location.LocationId,
                    //    Address = deliveryLocation.Location.Address
                    //},
                    //ProductDeliveryLocations = deliveryLocation.ProductDeliveryLocations.Select(pdl => new GetProductDeliveryLocationDto
                    //{
                    //    ProductId = pdl.ProductId,
                    //    DeliveryLocationId = pdl.DeliveryLocationId
                    //}).ToList()
                };
        }

        public async Task<List<GetDeliveryLocationDto>> GetAllDeliveryLocationsAsync()
        {
            var deliveryLocations = await _deliveryLocationRepository.GetAllAsync();

            return deliveryLocations.Select(dl => new GetDeliveryLocationDto
            {
                DeliveryLocationId = dl.DeliveryLocationId,
                GlobalShipLocationId = dl.GlobalShipLocationId,
                Name = dl.Name,
                LocationId = dl.LocationId,
                ProductDeliveryLocationIds = dl.ProductDeliveryLocations.Select(pdl => pdl.DeliveryLocationId).ToArray()
                //Location = new GetLocationDto
                //{
                //    LocationId = dl.Location.LocationId,
                //    Address = dl.Location.Address
                //},
                //ProductDeliveryLocations = dl.ProductDeliveryLocations.Select(pdl => new GetProductDeliveryLocationDto
                //{
                //    ProductId = pdl.ProductId,
                //    DeliveryLocationId = pdl.DeliveryLocationId
                //}).ToList()
            }).ToList();
        }

        public async Task CreateDeliveryLocationAsync(CreateDeliveryLocationDto deliveryLocationDto)
        {
            var location = await _locationService.GetLocationByIdAsync(deliveryLocationDto.LocationId) ??
                throw new Exception("Location not found");

            var deliveryLocation = new DeliveryLocation
            {
                GlobalShipLocationId = deliveryLocationDto.GlobalShipLocationId,
                Name = deliveryLocationDto.Name,
                LocationId = deliveryLocationDto.LocationId
            };

            await _deliveryLocationRepository.AddAsync(deliveryLocation);
        }

        public async Task UpdateDeliveryLocationAsync(int deliveryLocationId, UpdateDeliveryLocationDto deliveryLocationDto)
        {
            var deliveryLocation = await _deliveryLocationRepository.GetByIdAsync(deliveryLocationId) ??
                throw new Exception("DeliveryLocation not found");

            _ = await _locationService.GetLocationByIdAsync(deliveryLocationDto.LocationId) ??
                throw new Exception("Location not found");

            deliveryLocation.GlobalShipLocationId = deliveryLocationDto.GlobalShipLocationId;
            deliveryLocation.Name = deliveryLocationDto.Name;
            deliveryLocation.LocationId = deliveryLocationDto.LocationId;

            await _deliveryLocationRepository.UpdateAsync(deliveryLocation);
        }

        public async Task DeleteDeliveryLocationAsync(int deliveryLocationId)
        {
            await _deliveryLocationRepository.DeleteAsync(deliveryLocationId);
        }
    }
}