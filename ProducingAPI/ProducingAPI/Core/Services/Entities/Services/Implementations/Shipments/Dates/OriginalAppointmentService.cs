using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.OriginalAppointmentDate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates
{
    public class OriginalAppointmentDateService(
            IOriginalAppointmentDateRepository originalAppointmentDateRepository,
            IAppointmentService appointmentService) : IOriginalAppointmentDateService
    {
        private readonly IOriginalAppointmentDateRepository _originalAppointmentDateRepository = originalAppointmentDateRepository;
        private readonly IAppointmentService _appointmentService = appointmentService;

        public async Task<GetOriginalAppointmentDateDto> GetOriginalAppointmentDateByIdAsync(int originalAppointmentDateId)
        {
            var originalAppointmentDate = await _originalAppointmentDateRepository.GetByIdAsync(originalAppointmentDateId) ??
                throw new Exception("OriginalAppointmentDate not found");

            return new GetOriginalAppointmentDateDto
            {
                OriginalAppointmentDateId = originalAppointmentDate.OriginalAppointmentDateId,
                SchedulingType = originalAppointmentDate.SchedulingType,
                AppointmentId = originalAppointmentDate.AppointmentId
                //Appointment = new GetAppointmentDto
                //{
                //    AppointmentId = originalAppointmentDate.Appointment.AppointmentId,
                //    ConfirmationNumber = originalAppointmentDate.Appointment.ConfirmationNumber,
                //    StartDate = originalAppointmentDate.Appointment.StartDate,
                //    EndDate = originalAppointmentDate.Appointment.EndDate,
                //    TimeZone = originalAppointmentDate.Appointment.TimeZone,
                //    HasTime = originalAppointmentDate.Appointment.HasTime
                //}
            };
        }

        public async Task<List<GetOriginalAppointmentDateDto>> GetAllOriginalAppointmentDatesAsync()
        {
            var originalAppointmentDates = await _originalAppointmentDateRepository.GetAllAsync();

            return originalAppointmentDates.Select(o => new GetOriginalAppointmentDateDto
            {
                OriginalAppointmentDateId = o.OriginalAppointmentDateId,
                SchedulingType = o.SchedulingType,
                AppointmentId = o.AppointmentId
                //Appointment = new GetAppointmentDto
                //{
                //    AppointmentId = o.Appointment.AppointmentId,
                //    ConfirmationNumber = o.Appointment.ConfirmationNumber,
                //    StartDate = o.Appointment.StartDate,
                //    EndDate = o.Appointment.EndDate,
                //    TimeZone = o.Appointment.TimeZone,
                //    HasTime = o.Appointment.HasTime
                //}
            }).ToList();
        }

        public async Task CreateOriginalAppointmentDateAsync(CreateOriginalAppointmentDateDto originalAppointmentDateDto)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(originalAppointmentDateDto.AppointmentId) ??
                throw new Exception("Appointment not found");

            var originalAppointmentDate = new OriginalAppointmentDate
            {
                SchedulingType = originalAppointmentDateDto.SchedulingType,
                AppointmentId = originalAppointmentDateDto.AppointmentId
            };

            await _originalAppointmentDateRepository.AddAsync(originalAppointmentDate);
        }

        public async Task UpdateOriginalAppointmentDateAsync(int originalAppointmentDateId, UpdateOriginalAppointmentDateDto originalAppointmentDateDto)
        {
            var originalAppointmentDate = await _originalAppointmentDateRepository.GetByIdAsync(originalAppointmentDateId) ??
                throw new Exception("OriginalAppointmentDate not found");

            var appointment = await _appointmentService.GetAppointmentByIdAsync(originalAppointmentDateDto.AppointmentId) ??
                throw new Exception("Appointment not found");

            originalAppointmentDate.SchedulingType = originalAppointmentDateDto.SchedulingType;
            originalAppointmentDate.AppointmentId = originalAppointmentDateDto.AppointmentId;

            await _originalAppointmentDateRepository.UpdateAsync(originalAppointmentDate);
        }

        public async Task DeleteOriginalAppointmentDateAsync(int originalAppointmentDateId)
        {
            await _originalAppointmentDateRepository.DeleteAsync(originalAppointmentDateId);
        }
    }
}
