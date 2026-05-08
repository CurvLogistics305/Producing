using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentRange;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.ShipmentStartDate;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates
{
    public class AppointmentRangeService(
            IAppointmentRangeRepository appointmentRangeRepository,
            IShipmentStartDateService shipmentDateService) : IAppointmentRangeService
    {
        private readonly IAppointmentRangeRepository _appointmentRangeRepository = appointmentRangeRepository;
        private readonly IShipmentStartDateService _shipmentStartDateService = shipmentDateService;

        // Get a specific AppointmentRange by AppointmentRangeId
        public async Task<GetAppointmentRangeDto> GetAppointmentRangeByIdAsync(int appointmentRangeId)
        {
            var appointmentRange = await _appointmentRangeRepository.GetByIdAsync(appointmentRangeId) ?? throw new Exception("AppointmentRange not found");
            var fromShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(appointmentRange.FromShipmentDateId);
            var toShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(appointmentRange.ToShipmentDateId);

            return new GetAppointmentRangeDto
            {
                AppointmentRangeId = appointmentRange.AppointmentRangeId,
                From = new GetShipmentStartDateDto
                {
                    ShipmentStartDateId = fromShipmentDate.ShipmentStartDateId,
                    Date = fromShipmentDate.Date
                },
                To = new GetShipmentStartDateDto
                {
                    ShipmentStartDateId = toShipmentDate.ShipmentStartDateId,
                    Date = toShipmentDate.Date
                }
            };
        }

        // Get all AppointmentRanges
        public async Task<List<GetAppointmentRangeDto>> GetAllAppointmentRangesAsync()
        {
            var appointmentRanges = await _appointmentRangeRepository.GetAllAsync();
            var appointmentRangeDtos = new List<GetAppointmentRangeDto>();

            foreach (var ar in appointmentRanges)
            {
                var fromShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(ar.FromShipmentDateId);
                var toShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(ar.ToShipmentDateId);

                appointmentRangeDtos.Add(new GetAppointmentRangeDto
                {
                    AppointmentRangeId = ar.AppointmentRangeId,
                    From = new GetShipmentStartDateDto
                    {
                        ShipmentStartDateId = fromShipmentDate.ShipmentStartDateId,
                        Date = fromShipmentDate.Date
                    },
                    To = new GetShipmentStartDateDto
                    {
                        ShipmentStartDateId = toShipmentDate.ShipmentStartDateId,
                        Date = toShipmentDate.Date
                    }
                });
            }

            return appointmentRangeDtos;
        }

        // Create a new AppointmentRange
        public async Task CreateAppointmentRangeAsync(CreateAppointmentRangeDto appointmentRangeDto)
        {
            // Validate shipment dates using ShipmentDateService
            var fromShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(appointmentRangeDto.FromShipmentDateId);
            var toShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(appointmentRangeDto.ToShipmentDateId);

            if (fromShipmentDate == null || toShipmentDate == null)
                throw new Exception("ShipmentStartDate not found");

            var appointmentRange = new AppointmentRange
            {
                FromShipmentDateId = appointmentRangeDto.FromShipmentDateId,
                ToShipmentDateId = appointmentRangeDto.ToShipmentDateId
            };

            await _appointmentRangeRepository.AddAsync(appointmentRange);
        }

        // Update an existing AppointmentRange
        public async Task UpdateAppointmentRangeAsync(int appointmentRangeId, UpdateAppointmentRangeDto appointmentRangeDto)
        {
            var appointmentRange = await _appointmentRangeRepository.GetByIdAsync(appointmentRangeId) ??
                throw new Exception("AppointmentRange not found");

            // Validate shipment dates using ShipmentDateService
            var fromShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(appointmentRangeDto.FromShipmentDateId);
            var toShipmentDate = await _shipmentStartDateService.GetShipmentStartDateByIdAsync(appointmentRangeDto.ToShipmentDateId);

            if (fromShipmentDate == null || toShipmentDate == null)
                throw new Exception("ShipmentDate not found");

            appointmentRange.FromShipmentDateId = appointmentRangeDto.FromShipmentDateId;
            appointmentRange.ToShipmentDateId = appointmentRangeDto.ToShipmentDateId;

            await _appointmentRangeRepository.UpdateAsync(appointmentRange);
        }

        // Delete an AppointmentRange by AppointmentRangeId
        public async Task DeleteAppointmentRangeAsync(int appointmentRangeId)
        {
            await _appointmentRangeRepository.DeleteAsync(appointmentRangeId);
        }
    }
}
