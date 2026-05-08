using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps.PickUpLocation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.PickUps;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.PickUps
{
    public class PickUpLocationService(
        IPickUpLocationRepository pickUpLocationRepository,
        ILocationService locationService) : IPickUpLocationService
    {
        private readonly IPickUpLocationRepository _pickUpLocationRepository = pickUpLocationRepository;
        private readonly ILocationService _locationService = locationService;

        // Get a specific PickUpLocation by PickUpLocationId
        public async Task<GetPickUpLocationDto> GetPickUpLocationByIdAsync(int pickUpLocationId)
        {
            var pickUpLocation = await _pickUpLocationRepository.GetByIdAsync(pickUpLocationId);

            return pickUpLocation == null
                ? throw new Exception("PickUpLocation not found")
                : new GetPickUpLocationDto
                {
                    PickUpLocationId = pickUpLocation.PickUpLocationId,
                    GlobalShipLocationId = pickUpLocation.GlobalShipLocationId,
                    Name = pickUpLocation.Name,
                    LocationId = pickUpLocation.LocationId, // Direct Location ID mapping
                    ProductPickUpLocationIds = pickUpLocation.ProductPickUpLocations
                    .Select(ppl => ppl.ProductId) // Only return Product IDs as requested
                    .ToList()
                };
            //NOTE: Kjo ke forma paraprake, ignore/remove
            //Location = new GetLocationDto
            //{
            //    LocationId = pickUpLocation.Location.LocationId,
            //    Address = pickUpLocation.Location.Address
            //},
            //ProductPickUpLocations = pickUpLocation.ProductPickUpLocations.Select(ppl => new GetProductPickUpLocationDto
            //{
            //    ProductId = ppl.ProductId,
            //    PickUpLocationId = ppl.PickUpLocationId
            //}
        }

        // Get all PickUpLocations
        public async Task<List<GetPickUpLocationDto>> GetAllPickUpLocationsAsync()
        {
            var pickUpLocations = await _pickUpLocationRepository.GetAllAsync();

            // Map only the necessary IDs and data for the DTO
            return pickUpLocations.Select(pl => new GetPickUpLocationDto
            {
                PickUpLocationId = pl.PickUpLocationId,
                GlobalShipLocationId = pl.GlobalShipLocationId,
                Name = pl.Name,
                LocationId = pl.LocationId, // Direct Location ID mapping
                ProductPickUpLocationIds = pl.ProductPickUpLocations
                    .Select(ppl => ppl.ProductId) // Only return Product IDs as requested
                    .ToList()
            }).ToList();
        }

        // Create a new PickUpLocation
        public async Task<int> CreatePickUpLocationAsync(CreatePickUpLocationDto pickUpLocationDto)
        {
            // Validate that the Location exists using LocationService
            _ = await _locationService.GetLocationByIdAsync(pickUpLocationDto.LocationId) ??
                throw new Exception("Location not found");

            var pickUpLocation = new PickUpLocation
            {
                GlobalShipLocationId = pickUpLocationDto.GlobalShipLocationId,
                Name = pickUpLocationDto.Name,
                LocationId = pickUpLocationDto.LocationId
            };

            await _pickUpLocationRepository.AddAsync(pickUpLocation);

            return pickUpLocation.PickUpLocationId;
        }

        // Update an existing PickUpLocation
        public async Task UpdatePickUpLocationAsync(int pickUpLocationId, UpdatePickUpLocationDto pickUpLocationDto)
        {
            var pickUpLocation = await _pickUpLocationRepository.GetByIdAsync(pickUpLocationId) ??
                throw new Exception("PickUpLocation not found");

            // Validate that the Location exists using LocationService
            _ = await _locationService.GetLocationByIdAsync(pickUpLocationDto.LocationId) ??
                throw new Exception("Location not found");

            pickUpLocation.GlobalShipLocationId = pickUpLocationDto.GlobalShipLocationId;
            pickUpLocation.Name = pickUpLocationDto.Name;
            pickUpLocation.LocationId = pickUpLocationDto.LocationId;

            await _pickUpLocationRepository.UpdateAsync(pickUpLocation);
        }

        // Delete a PickUpLocation by PickUpLocationId
        public async Task DeletePickUpLocationAsync(int pickUpLocationId)
        {
            await _pickUpLocationRepository.DeleteAsync(pickUpLocationId);
        }
    }
}
