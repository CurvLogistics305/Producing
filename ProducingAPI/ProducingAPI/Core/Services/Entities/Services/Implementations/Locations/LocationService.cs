using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Locations;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Locations
{
    public class LocationService(ILocationRepository locationRepository) : ILocationService
    {
        private readonly ILocationRepository _locationRepository = locationRepository;

        public async Task<GetLocationDto> GetLocationByIdAsync(int locationId)
        {
            var location = await _locationRepository.GetByIdAsync(locationId);

            return location == null
                ? throw new Exception("Location not found")
                : new GetLocationDto
                {
                    // BaseEntityDto
                    CreatedById = location.CreatedById,
                    UpdatedById = location.UpdatedById,
                    CreatedDate = location.CreatedDate,
                    LastUpdatedOn = location.LastUpdatedOn,

                    LocationId = location.LocationId,
                    ContactInfoId = location.ContactInfoId,

                    Name = location.Name,
                    LocationType = location.LocationType,

                    HoursOfOperation = location.HoursOfOperation,
                    ShippingHours = location.ShippingHours,
                    ReceivingHours = location.ReceivingHours,

                    CrossDock = location.CrossDock,
                    ColdStorage = location.ColdStorage,
                    Warehouse = location.Warehouse,
                    UseApptAsDwellTime = location.UseApptAsDwellTime,

                    LoCode = location.LoCode,
                    SpecialInstructions = location.SpecialInstructions,
                    Directions = location.Directions,
                    SchedulingInfo = location.SchedulingInfo,
                    LtlShipmentService = location.LtlShipmentService,

                    City = location.City,
                    State = location.State,

                    Lon = location.Lon,
                    Lat = location.Lat,

                    NextEta = location.NextEta,
                    NextEtaCalVal = location.NextEtaCalVal,
                    NextArrivalTime = location.NextArrivalTime,
                    NextMiles = location.NextMiles
                };
        }

        public async Task<PaginatedResult<GetLocationDto>> GetLocationsPaginatedAsync(LocationQueryParameters parameters)
        {
            return await _locationRepository.GetLocationsPaginatedAsync(parameters);
        }

        //NOTE: To be removed
        public async Task<List<GetLocationDto>> GetAllLocationsAsync()
        {
            var locations = await _locationRepository.GetAllAsync();

            return [.. locations.Select(l => new GetLocationDto
            {
                // BaseEntityDto
                CreatedById = l.CreatedById,
                UpdatedById = l.UpdatedById,
                CreatedDate = l.CreatedDate,
                LastUpdatedOn = l.LastUpdatedOn,

                // Location fields
                LocationId = l.LocationId,
                ContactInfoId = l.ContactInfoId,

                Name = l.Name,
                LocationType = l.LocationType,

                HoursOfOperation = l.HoursOfOperation,
                ShippingHours = l.ShippingHours,
                ReceivingHours = l.ReceivingHours,

                CrossDock = l.CrossDock,
                ColdStorage = l.ColdStorage,
                Warehouse = l.Warehouse,
                UseApptAsDwellTime = l.UseApptAsDwellTime,

                LoCode = l.LoCode,
                SpecialInstructions = l.SpecialInstructions,
                Directions = l.Directions,
                SchedulingInfo = l.SchedulingInfo,
                LtlShipmentService = l.LtlShipmentService,

                City = l.City,
                State = l.State,

                Lon = l.Lon,
                Lat = l.Lat,

                NextEta = l.NextEta,
                NextEtaCalVal = l.NextEtaCalVal,
                NextArrivalTime = l.NextArrivalTime,
                NextMiles = l.NextMiles
            })];
        }

        public async Task<int> CreateLocationAsync(CreateLocationDto locationDto)
        {
            var location = new Location
            {
                ContactInfoId = locationDto.ContactInfoId ?? null, // Nullable
                Name = locationDto.Name,
                LocationType = locationDto.LocationType,

                HoursOfOperation = locationDto.HoursOfOperation,
                ShippingHours = locationDto.ShippingHours,
                ReceivingHours = locationDto.ReceivingHours,

                CrossDock = locationDto.CrossDock,
                ColdStorage = locationDto.ColdStorage,
                Warehouse = locationDto.Warehouse,
                UseApptAsDwellTime = locationDto.UseApptAsDwellTime,

                LoCode = locationDto.LoCode,
                SpecialInstructions = locationDto.SpecialInstructions,
                Directions = locationDto.Directions,
                SchedulingInfo = locationDto.SchedulingInfo,
                LtlShipmentService = locationDto.LtlShipmentService,

                City = locationDto.City,
                State = locationDto.State,

                Lon = locationDto.Lon,
                Lat = locationDto.Lat,

                NextEta = locationDto.NextEta,
                NextEtaCalVal = locationDto.NextEtaCalVal,
                NextArrivalTime = locationDto.NextArrivalTime,
                NextMiles = locationDto.NextMiles
            };

            await _locationRepository.AddAsync(location);

            return location.LocationId;
        }

        public async Task UpdateLocationAsync(int locationId, UpdateLocationDto locationDto)
        {
            var location = await _locationRepository.GetByIdAsync(locationId)
                ?? throw new Exception("Location not found");

            // only overwrite if provided
            if (locationDto.ContactInfoId.HasValue) location.ContactInfoId = locationDto.ContactInfoId.Value;

            if (locationDto.Name != null) location.Name = locationDto.Name;
            if (locationDto.LocationType != null) location.LocationType = locationDto.LocationType;

            if (locationDto.HoursOfOperation != null) location.HoursOfOperation = locationDto.HoursOfOperation;
            if (locationDto.ShippingHours != null) location.ShippingHours = locationDto.ShippingHours;
            if (locationDto.ReceivingHours != null) location.ReceivingHours = locationDto.ReceivingHours;

            location.CrossDock = locationDto.CrossDock;
            location.ColdStorage = locationDto.ColdStorage;
            location.Warehouse = locationDto.Warehouse;
            location.UseApptAsDwellTime = locationDto.UseApptAsDwellTime;

            if (locationDto.LoCode != null) location.LoCode = locationDto.LoCode;
            if (locationDto.SpecialInstructions != null) location.SpecialInstructions = locationDto.SpecialInstructions;
            if (locationDto.Directions != null) location.Directions = locationDto.Directions;
            if (locationDto.SchedulingInfo != null) location.SchedulingInfo = locationDto.SchedulingInfo;
            if (locationDto.LtlShipmentService != null) location.LtlShipmentService = locationDto.LtlShipmentService;

            if (locationDto.City != null) location.City = locationDto.City;
            if (locationDto.State != null) location.State = locationDto.State;

            location.Lon = locationDto.Lon;
            location.Lat = locationDto.Lat;

            if (locationDto.NextEta != null) location.NextEta = locationDto.NextEta;
            if (locationDto.NextEtaCalVal != null) location.NextEtaCalVal = locationDto.NextEtaCalVal;
            
            location.NextArrivalTime = locationDto.NextArrivalTime;          
            location.NextMiles = locationDto.NextMiles;

            // audit
            location.UpdatedById = locationDto.UpdatedById;

            await _locationRepository.UpdateAsync(location);
        }

        public async Task DeleteLocationAsync(int locationId)
        {
            await _locationRepository.DeleteAsync(locationId);
        }
    }
}
