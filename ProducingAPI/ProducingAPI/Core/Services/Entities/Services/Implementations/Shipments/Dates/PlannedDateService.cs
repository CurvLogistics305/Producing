using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.PlannedDate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates
{
    public class PlannedDateService : IPlannedDateService
    {
        private readonly IPlannedDateRepository _plannedDateRepository;
        private readonly IAppointmentService _appointmentService;

        public PlannedDateService(IPlannedDateRepository plannedDateRepository, IAppointmentService appointmentService)
        {
            _plannedDateRepository = plannedDateRepository;
            _appointmentService = appointmentService;
        }

        public async Task<GetPlannedDateDto> GetPlannedDateByIdAsync(int plannedDateId)
        {
            var plannedDate = await _plannedDateRepository.GetByIdAsync(plannedDateId) ??
                throw new Exception("PlannedDate not found");

            return new GetPlannedDateDto
            {
                PlannedDateId = plannedDate.PlannedDateId,
                SchedulingType = plannedDate.SchedulingType,
                AppointmentId = plannedDate.AppointmentId
                //Appointment = new GetAppointmentDto
                //{
                //    AppointmentId = plannedDate.Appointment.AppointmentId,
                //    ConfirmationNumber = plannedDate.Appointment.ConfirmationNumber,
                //    StartDate = plannedDate.Appointment.StartDate,
                //    EndDate = plannedDate.Appointment.EndDate,
                //    TimeZone = plannedDate.Appointment.TimeZone,
                //    HasTime = plannedDate.Appointment.HasTime
                //}
            };
        }

        public async Task<List<GetPlannedDateDto>> GetAllPlannedDatesAsync()
        {
            var plannedDates = await _plannedDateRepository.GetAllAsync();

            return plannedDates.Select(pd => new GetPlannedDateDto
            {
                PlannedDateId = pd.PlannedDateId,
                SchedulingType = pd.SchedulingType,
                AppointmentId = pd.AppointmentId
                //Appointment = new GetAppointmentDto
                //{
                //    AppointmentId = pd.Appointment.AppointmentId,
                //    ConfirmationNumber = pd.Appointment.ConfirmationNumber,
                //    StartDate = pd.Appointment.StartDate,
                //    EndDate = pd.Appointment.EndDate,
                //    TimeZone = pd.Appointment.TimeZone,
                //    HasTime = pd.Appointment.HasTime
                //}
            }).ToList();
        }

        public async Task CreatePlannedDateAsync(CreatePlannedDateDto plannedDateDto)
        {
            _ = await _appointmentService.GetAppointmentByIdAsync(plannedDateDto.AppointmentId) ??
                throw new Exception("Appointment not found");

            var plannedDate = new PlannedDate
            {
                SchedulingType = plannedDateDto.SchedulingType,
                AppointmentId = plannedDateDto.AppointmentId
            };

            await _plannedDateRepository.AddAsync(plannedDate);
        }

        public async Task UpdatePlannedDateAsync(int plannedDateId, UpdatePlannedDateDto plannedDateDto)
        {
            var plannedDate = await _plannedDateRepository.GetByIdAsync(plannedDateId) ??
                throw new Exception("PlannedDate not found");
            _ = await _appointmentService.GetAppointmentByIdAsync(plannedDateDto.AppointmentId) ??
                throw new Exception("Appointment not found");

            plannedDate.SchedulingType = plannedDateDto.SchedulingType;
            plannedDate.AppointmentId = plannedDateDto.AppointmentId;

            await _plannedDateRepository.UpdateAsync(plannedDate);
        }

        public async Task DeletePlannedDateAsync(int plannedDateId)
        {
            await _plannedDateRepository.DeleteAsync(plannedDateId);
        }
    }
}
