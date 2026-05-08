using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentService;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Shipments.Dates;

namespace ProducingAPI.Core.Services.Entities.Implementations.Shipments.Dates
{
    public class AppointmentServiceService(IAppointmentServiceRepository appointmentServiceRepository) : IAppointmentServiceService
    {
        private readonly IAppointmentServiceRepository _appointmentServiceRepository = appointmentServiceRepository;

        public async Task<GetAppointmentServiceDto> GetAppointmentServiceByIdAsync(int appointmentServiceId)
        {
            var appointmentService = await _appointmentServiceRepository.GetByIdAsync(appointmentServiceId);

            return appointmentService == null
                ? throw new Exception("AppointmentService not found")
                : new GetAppointmentServiceDto
                {
                    AppointmentServiceId = appointmentService.AppointmentServiceId,
                    Key = appointmentService.Key,
                    Value = appointmentService.Value
                };
        }

        public async Task<List<GetAppointmentServiceDto>> GetAllAppointmentServicesAsync()
        {
            var appointmentServices = await _appointmentServiceRepository.GetAllAsync();

            return appointmentServices.Select(aS => new GetAppointmentServiceDto
            {
                AppointmentServiceId = aS.AppointmentServiceId,
                Key = aS.Key,
                Value = aS.Value
            }).ToList();
        }

        public async Task CreateAppointmentServiceAsync(CreateAppointmentServiceDto appointmentServiceDto)
        {
            var appointmentService = new ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates.AppointmentService
            {
                Key = appointmentServiceDto.Key,
                Value = appointmentServiceDto.Value
            };

            await _appointmentServiceRepository.AddAsync(appointmentService);
        }

        public async Task UpdateAppointmentServiceAsync(int appointmentServiceId, UpdateAppointmentServiceDto appointmentServiceDto)
        {
            var appointmentService = await _appointmentServiceRepository.GetByIdAsync(appointmentServiceId) ??
                throw new Exception("AppointmentService not found");

            appointmentService.Key = appointmentServiceDto.Key;
            appointmentService.Value = appointmentServiceDto.Value;

            await _appointmentServiceRepository.UpdateAsync(appointmentService);
        }

        public async Task DeleteAppointmentServiceAsync(int appointmentServiceId)
        {
            await _appointmentServiceRepository.DeleteAsync(appointmentServiceId);
        }
    }
}
