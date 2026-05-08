using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.Appointments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Shipments.Dates
{
    public class AppointmentService(IAppointmentRepository appointmentRepository, 
        IAppointmentAttributeService appointmentAttributeService) : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository = appointmentRepository;
        private readonly IAppointmentAttributeService _appointmentAttributeService = appointmentAttributeService;

        public async Task<GetAppointmentDto> GetAppointmentByIdAsync(int appointmentId)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
            return appointment == null
                ? throw new Exception("Appointment not found")
                : new GetAppointmentDto
                {
                    AppointmentId = appointment.AppointmentId,
                    ConfirmationNumber = appointment.ConfirmationNumber,
                    StartDate = appointment.StartDate,
                    EndDate = appointment.EndDate,
                    TimeZone = appointment.TimeZone,
                    HasTime = appointment.HasTime
                    //,
                    //AppointmentAttributeId = appointment.AppointmentAttributeId,
                    //AppointmentAttribute = new GetAppointmentAttributeDto
                    //{
                    //    // Mapping logic for AppointmentAttribute
                    //}
                };
        }

        public async Task<List<GetAppointmentDto>> GetAllAppointmentsAsync()
        {
            var appointments = await _appointmentRepository.GetAllAsync();
            return [.. appointments.Select(a => new GetAppointmentDto
            {
                AppointmentId = a.AppointmentId,
                ConfirmationNumber = a.ConfirmationNumber,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                TimeZone = a.TimeZone,
                HasTime = a.HasTime
                //,
                //AppointmentAttributeId = a.AppointmentAttributeId
                //,
                //AppointmentAttribute = new GetAppointmentAttributeDto
                //{
                //    // Mapping logic for AppointmentAttribute
                //}
            })];
        }

        public async Task<int> CreateAppointmentAsync(CreateAppointmentDto appointmentDto)
        {
            //if (appointmentDto.AppointmentAttributeId.HasValue)
            //    _ = await _appointmentAttributeService.GetAppointmentAttributeByIdAsync(
            //        appointmentDto.AppointmentAttributeId.Value
            //    ) ?? throw new Exception("AppointmentAttribute not found");

            var appointment = new Appointment
            {
                ConfirmationNumber = appointmentDto.ConfirmationNumber,
                StartDate = appointmentDto.StartDate,
                EndDate = appointmentDto.EndDate,
                TimeZone = appointmentDto.TimeZone,
                HasTime = appointmentDto.HasTime
                //,
                //AppointmentAttributeId = appointmentDto.AppointmentAttributeId
            };

            await _appointmentRepository.AddAsync(appointment);

            return appointment.AppointmentId;
        }

        public async Task UpdateAppointmentAsync(int appointmentId, UpdateAppointmentDto appointmentDto)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(appointmentId) ??
                throw new Exception("Appointment not found");

            //if (appointmentDto.AppointmentAttributeId.HasValue)
            //    _ = await _appointmentAttributeService.GetAppointmentAttributeByIdAsync(
            //        appointmentDto.AppointmentAttributeId.Value
            //    ) ?? throw new Exception("AppointmentAttribute not found");

            appointment.ConfirmationNumber = appointmentDto.ConfirmationNumber;
            appointment.StartDate = appointmentDto.StartDate;
            appointment.EndDate = appointmentDto.EndDate;
            appointment.TimeZone = appointmentDto.TimeZone;
            appointment.HasTime = appointmentDto.HasTime;
            //appointment.AppointmentAttributeId = appointmentDto.AppointmentAttributeId;

            await _appointmentRepository.UpdateAsync(appointment);
        }

        public async Task DeleteAppointmentAsync(int appointmentId)
        {
            await _appointmentRepository.DeleteAsync(appointmentId);
        }
    }
}
