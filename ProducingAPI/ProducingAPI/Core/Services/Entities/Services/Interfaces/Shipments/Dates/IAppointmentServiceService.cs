using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentService;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates
{
    public interface IAppointmentServiceService
    {
        Task CreateAppointmentServiceAsync(CreateAppointmentServiceDto appointmentServiceDto);
        Task DeleteAppointmentServiceAsync(int appointmentServiceId);
        Task<List<GetAppointmentServiceDto>> GetAllAppointmentServicesAsync();
        Task<GetAppointmentServiceDto> GetAppointmentServiceByIdAsync(int appointmentServiceId);
        Task UpdateAppointmentServiceAsync(int appointmentServiceId, UpdateAppointmentServiceDto appointmentServiceDto);
    }
}
