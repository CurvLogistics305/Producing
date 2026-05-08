using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentRange;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates
{
    public interface IAppointmentRangeService
    {
        Task CreateAppointmentRangeAsync(CreateAppointmentRangeDto appointmentRangeDto);
        Task DeleteAppointmentRangeAsync(int appointmentRangeId);
        Task<List<GetAppointmentRangeDto>> GetAllAppointmentRangesAsync();
        Task<GetAppointmentRangeDto> GetAppointmentRangeByIdAsync(int appointmentRangeId);
        Task UpdateAppointmentRangeAsync(int appointmentRangeId, UpdateAppointmentRangeDto appointmentRangeDto);
    }
}
