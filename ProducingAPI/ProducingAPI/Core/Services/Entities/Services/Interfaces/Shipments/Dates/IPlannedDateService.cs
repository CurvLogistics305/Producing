using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.PlannedDate;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates
{
    public interface IPlannedDateService
    {
        Task CreatePlannedDateAsync(CreatePlannedDateDto plannedDateDto);
        Task DeletePlannedDateAsync(int plannedDateId);
        Task<List<GetPlannedDateDto>> GetAllPlannedDatesAsync();
        Task<GetPlannedDateDto> GetPlannedDateByIdAsync(int plannedDateId);
        Task UpdatePlannedDateAsync(int plannedDateId, UpdatePlannedDateDto plannedDateDto);
    }
}
