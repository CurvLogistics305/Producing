using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentAttribute;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates
{
    public interface IAppointmentAttributeService
    {
        Task<int> CreateAppointmentAttributeAsync(CreateAppointmentAttributeDto dto);
        Task DeleteAppointmentAttributeAsync(int appointmentAttributeId);
        Task<List<GetAppointmentAttributeDto>> GetAllAppointmentAttributesAsync();
        Task<GetAppointmentAttributeDto> GetAppointmentAttributeByIdAsync(int appointmentAttributeId);
        Task UpdateAppointmentAttributeAsync(int appointmentAttributeId, UpdateAppointmentAttributeDto dto);
    }
}
