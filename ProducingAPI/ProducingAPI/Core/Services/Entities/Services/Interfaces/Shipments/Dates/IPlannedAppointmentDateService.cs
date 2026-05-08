using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.PlannedAppointmentDate;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates
{
    public interface IPlannedAppointmentDateService
    {
        Task CreatePlannedAppointmentDateAsync(CreatePlannedAppointmentDateDto plannedAppointmentDateDto);
        Task DeletePlannedAppointmentDateAsync(int plannedAppointmentDateId);
        Task<List<GetPlannedAppointmentDateDto>> GetAllPlannedAppointmentDatesAsync();
        Task<GetPlannedAppointmentDateDto> GetPlannedAppointmentDateByIdAsync(int plannedAppointmentDateId);
        Task UpdatePlannedAppointmentDateAsync(int plannedAppointmentDateId, UpdatePlannedAppointmentDateDto plannedAppointmentDateDto);
    }
}
