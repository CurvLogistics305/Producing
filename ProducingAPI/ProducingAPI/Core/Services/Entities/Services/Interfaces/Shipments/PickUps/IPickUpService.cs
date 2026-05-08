using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps
{
    public interface IPickUpService
    {
        Task<int> CreatePickUpAsync(CreatePickUpDto pickUpDto);
        Task DeletePickUpAsync(int pickUpId);
        Task<List<GetPickUpDto>> GetAllPickUpsAsync();
        Task<GetPickUpDto> GetPickUpByIdAsync(int pickUpId);
        Task UpdatePickUpAsync(int pickUpId, UpdatePickUpDto pickUpDto);
    }
}
