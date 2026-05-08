using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.OriginalAppointmentDate;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates
{
    public interface IOriginalAppointmentDateService
    {
        Task CreateOriginalAppointmentDateAsync(CreateOriginalAppointmentDateDto originalAppointmentDateDto);
        Task DeleteOriginalAppointmentDateAsync(int originalAppointmentDateId);
        Task<List<GetOriginalAppointmentDateDto>> GetAllOriginalAppointmentDatesAsync();
        Task<GetOriginalAppointmentDateDto> GetOriginalAppointmentDateByIdAsync(int originalAppointmentDateId);
        Task UpdateOriginalAppointmentDateAsync(int originalAppointmentDateId, UpdateOriginalAppointmentDateDto originalAppointmentDateDto);
    }
}
