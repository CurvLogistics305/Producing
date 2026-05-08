using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps.PickUpDates;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.PickUps
{
    public interface IPickUpDateService
    {
        Task<int> CreatePickUpDateAsync(CreatePickUpDateDto pickUpDateDto);
        Task DeletePickUpDateAsync(int pickUpDateId);
        Task<List<GetPickUpDateDto>> GetAllPickUpDatesAsync();
        Task<GetPickUpDateDto> GetPickUpDateByIdAsync(int pickUpDateId);
        Task UpdatePickUpDateAsync(int pickUpDateId, UpdatePickUpDateDto pickUpDateDto);
    }
}
