using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentLocationTracking;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments
{
    public class ShipmentLocationTrackingService(IShipmentLocationTrackingRepository shipmentLocationTrackingRepository) : IShipmentLocationTrackingService
    {
        private readonly IShipmentLocationTrackingRepository _shipmentLocationTrackingRepository = shipmentLocationTrackingRepository;

        public async Task<GetShipmentLocationTrackingDto> GetShipmentLocationTrackingByIdAsync(int shipmentLocationTrackingId)
        {
            var shipmentLocationTracking = await _shipmentLocationTrackingRepository.GetByIdAsync(shipmentLocationTrackingId);

            return shipmentLocationTracking == null
                ? throw new Exception("ShipmentLocationTracking not found")
                : new GetShipmentLocationTrackingDto
                {
                    ShipmentLocationTrackingId = shipmentLocationTracking.ShipmentLocationTrackingId,
                    ProviderName = shipmentLocationTracking.ProviderName,
                    Latitude = shipmentLocationTracking.Latitude,
                    Longitude = shipmentLocationTracking.Longitude,
                    TrackingIdentifierType = shipmentLocationTracking.TrackingIdentifierType,
                    TrackingIdentifierValue = shipmentLocationTracking.TrackingIdentifierValue,
                    Speed = shipmentLocationTracking.Speed,
                    SpeedUOM = shipmentLocationTracking.SpeedUOM,
                    Odometer = shipmentLocationTracking.Odometer,
                    OdometerUOM = shipmentLocationTracking.OdometerUOM,
                    Temperature = shipmentLocationTracking.Temperature,
                    TemperatureUOM = shipmentLocationTracking.TemperatureUOM,
                    PingDateTime = shipmentLocationTracking.PingDateTime
                };
        }

        public async Task<List<GetShipmentLocationTrackingDto>> GetAllShipmentLocationTrackingsAsync()
        {
            var shipmentLocationTrackings = await _shipmentLocationTrackingRepository.GetAllAsync();

            return shipmentLocationTrackings.Select(slt => new GetShipmentLocationTrackingDto
            {
                ShipmentLocationTrackingId = slt.ShipmentLocationTrackingId,
                ProviderName = slt.ProviderName,
                Latitude = slt.Latitude,
                Longitude = slt.Longitude,
                TrackingIdentifierType = slt.TrackingIdentifierType,
                TrackingIdentifierValue = slt.TrackingIdentifierValue,
                Speed = slt.Speed,
                SpeedUOM = slt.SpeedUOM,
                Odometer = slt.Odometer,
                OdometerUOM = slt.OdometerUOM,
                Temperature = slt.Temperature,
                TemperatureUOM = slt.TemperatureUOM,
                PingDateTime = slt.PingDateTime
            }).ToList();
        }

        public async Task<int> CreateShipmentLocationTrackingAsync(CreateShipmentLocationTrackingDto shipmentLocationTrackingDto)
        {
            var shipmentLocationTracking = new ShipmentLocationTracking
            {
                ProviderName = shipmentLocationTrackingDto.ProviderName,
                Latitude = shipmentLocationTrackingDto.Latitude,
                Longitude = shipmentLocationTrackingDto.Longitude,
                TrackingIdentifierType = shipmentLocationTrackingDto.TrackingIdentifierType,
                TrackingIdentifierValue = shipmentLocationTrackingDto.TrackingIdentifierValue,
                Speed = shipmentLocationTrackingDto.Speed,
                SpeedUOM = shipmentLocationTrackingDto.SpeedUOM,
                Odometer = shipmentLocationTrackingDto.Odometer,
                OdometerUOM = shipmentLocationTrackingDto.OdometerUOM,
                Temperature = shipmentLocationTrackingDto.Temperature,
                TemperatureUOM = shipmentLocationTrackingDto.TemperatureUOM,
                PingDateTime = shipmentLocationTrackingDto.PingDateTime
            };

            await _shipmentLocationTrackingRepository.AddAsync(shipmentLocationTracking);

            return shipmentLocationTracking.ShipmentLocationTrackingId;
        }

        public async Task UpdateShipmentLocationTrackingAsync(int shipmentLocationTrackingId, UpdateShipmentLocationTrackingDto shipmentLocationTrackingDto)
        {
            var shipmentLocationTracking = await _shipmentLocationTrackingRepository.GetByIdAsync(shipmentLocationTrackingId) ??
                throw new Exception("ShipmentLocationTracking not found");

            shipmentLocationTracking.ProviderName = shipmentLocationTrackingDto.ProviderName;
            shipmentLocationTracking.Latitude = shipmentLocationTrackingDto.Latitude;
            shipmentLocationTracking.Longitude = shipmentLocationTrackingDto.Longitude;
            shipmentLocationTracking.TrackingIdentifierType = shipmentLocationTrackingDto.TrackingIdentifierType;
            shipmentLocationTracking.TrackingIdentifierValue = shipmentLocationTrackingDto.TrackingIdentifierValue;
            shipmentLocationTracking.Speed = shipmentLocationTrackingDto.Speed;
            shipmentLocationTracking.SpeedUOM = shipmentLocationTrackingDto.SpeedUOM;
            shipmentLocationTracking.Odometer = shipmentLocationTrackingDto.Odometer;
            shipmentLocationTracking.OdometerUOM = shipmentLocationTrackingDto.OdometerUOM;
            shipmentLocationTracking.Temperature = shipmentLocationTrackingDto.Temperature;
            shipmentLocationTracking.TemperatureUOM = shipmentLocationTrackingDto.TemperatureUOM;
            shipmentLocationTracking.PingDateTime = shipmentLocationTrackingDto.PingDateTime;

            await _shipmentLocationTrackingRepository.UpdateAsync(shipmentLocationTracking);
        }

        public async Task DeleteShipmentLocationTrackingAsync(int shipmentLocationTrackingId)
        {
            await _shipmentLocationTrackingRepository.DeleteAsync(shipmentLocationTrackingId);
        }
    }
}
