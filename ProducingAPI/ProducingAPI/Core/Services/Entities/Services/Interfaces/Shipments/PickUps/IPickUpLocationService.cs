using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps.PickUpLocation;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps
{
    public interface IPickUpLocationService
    {
        Task<GetPickUpLocationDto> GetPickUpLocationByIdAsync(int pickUpLocationId);
        Task<List<GetPickUpLocationDto>> GetAllPickUpLocationsAsync();
        Task<int> CreatePickUpLocationAsync(CreatePickUpLocationDto pickUpLocationDto);
        Task UpdatePickUpLocationAsync(int pickUpLocationId, UpdatePickUpLocationDto pickUpLocationDto);
        Task DeletePickUpLocationAsync(int pickUpLocationId);
    }
}
