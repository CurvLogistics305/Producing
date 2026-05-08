using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.PlannedAppointmentDate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates
{
    public class PlannedAppointmentDateService : IPlannedAppointmentDateService
    {
        private readonly IPlannedAppointmentDateRepository _plannedAppointmentDateRepository;
        private readonly IAppointmentRangeService _appointmentRangeService;

        public PlannedAppointmentDateService(IPlannedAppointmentDateRepository plannedAppointmentDateRepository, IAppointmentRangeService appointmentRangeService)
        {
            _plannedAppointmentDateRepository = plannedAppointmentDateRepository;
            _appointmentRangeService = appointmentRangeService;
        }

        public async Task<GetPlannedAppointmentDateDto> GetPlannedAppointmentDateByIdAsync(int plannedAppointmentDateId)
        {
            var plannedAppointmentDate = await _plannedAppointmentDateRepository.GetByIdAsync(plannedAppointmentDateId);
            return plannedAppointmentDate == null
                ? throw new Exception("PlannedAppointmentDate not found")
                : new GetPlannedAppointmentDateDto
                {
                    PlannedAppointmentDateId = plannedAppointmentDate.PlannedAppointmentDateId,
                    SchedulingType = plannedAppointmentDate.SchedulingType,
                    AppointmentRangeId = plannedAppointmentDate.AppointmentRangeId
                    //AppointmentRange = new GetAppointmentRangeDto
                    //{
                    //    AppointmentRangeId = plannedAppointmentDate.AppointmentRange.AppointmentRangeId,
                    //    From = new GetShipmentDateDto
                    //    {
                    //        ShipmentDateId = plannedAppointmentDate.AppointmentRange.From.ShipmentDateId,
                    //        Date = plannedAppointmentDate.AppointmentRange.From.Date
                    //    },
                    //    To = new GetShipmentDateDto
                    //    {
                    //        ShipmentDateId = plannedAppointmentDate.AppointmentRange.To.ShipmentDateId,
                    //        Date = plannedAppointmentDate.AppointmentRange.To.Date
                    //    }
                    //}
                };
        }

        public async Task<List<GetPlannedAppointmentDateDto>> GetAllPlannedAppointmentDatesAsync()
        {
            var plannedAppointmentDates = await _plannedAppointmentDateRepository.GetAllAsync();

            return plannedAppointmentDates.Select(pad => new GetPlannedAppointmentDateDto
            {
                PlannedAppointmentDateId = pad.PlannedAppointmentDateId,
                SchedulingType = pad.SchedulingType,
                AppointmentRangeId = pad.AppointmentRangeId
                //AppointmentRange = new GetAppointmentRangeDto
                //{
                //    AppointmentRangeId = pad.AppointmentRange.AppointmentRangeId,
                //    From = new GetShipmentDateDto
                //    {
                //        ShipmentDateId = pad.AppointmentRange.From.ShipmentDateId,
                //        Date = pad.AppointmentRange.From.Date
                //    },
                //    To = new GetShipmentDateDto
                //    {
                //        ShipmentDateId = pad.AppointmentRange.To.ShipmentDateId,
                //        Date = pad.AppointmentRange.To.Date
                //    }
                //}
            }).ToList();
        }

        public async Task CreatePlannedAppointmentDateAsync(CreatePlannedAppointmentDateDto plannedAppointmentDateDto)
        {
            _ = await _appointmentRangeService.GetAppointmentRangeByIdAsync(plannedAppointmentDateDto.AppointmentRangeId) ??
                throw new Exception("AppointmentRange not found");

            var plannedAppointmentDate = new PlannedAppointmentDate
            {
                SchedulingType = plannedAppointmentDateDto.SchedulingType,
                AppointmentRangeId = plannedAppointmentDateDto.AppointmentRangeId
            };

            await _plannedAppointmentDateRepository.AddAsync(plannedAppointmentDate);
        }

        public async Task UpdatePlannedAppointmentDateAsync(int plannedAppointmentDateId, UpdatePlannedAppointmentDateDto plannedAppointmentDateDto)
        {
            var plannedAppointmentDate = await _plannedAppointmentDateRepository.GetByIdAsync(plannedAppointmentDateId) ??
                throw new Exception("PlannedAppointmentDate not found");

            _ = await _appointmentRangeService.GetAppointmentRangeByIdAsync(plannedAppointmentDateDto.AppointmentRangeId) ??
                throw new Exception("AppointmentRange not found");

            plannedAppointmentDate.SchedulingType = plannedAppointmentDateDto.SchedulingType;
            plannedAppointmentDate.AppointmentRangeId = plannedAppointmentDateDto.AppointmentRangeId;

            await _plannedAppointmentDateRepository.UpdateAsync(plannedAppointmentDate);
        }

        public async Task DeletePlannedAppointmentDateAsync(int plannedAppointmentDateId)
        {
            await _plannedAppointmentDateRepository.DeleteAsync(plannedAppointmentDateId);
        }
    }
}
