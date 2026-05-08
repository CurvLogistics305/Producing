using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.Appointments;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates
{
    public interface IAppointmentService
    {
        Task<int> CreateAppointmentAsync(CreateAppointmentDto appointmentDto);
        Task DeleteAppointmentAsync(int appointmentId);
        Task<List<GetAppointmentDto>> GetAllAppointmentsAsync();
        Task<GetAppointmentDto> GetAppointmentByIdAsync(int appointmentId);
        Task UpdateAppointmentAsync(int appointmentId, UpdateAppointmentDto appointmentDto);
    }
}
