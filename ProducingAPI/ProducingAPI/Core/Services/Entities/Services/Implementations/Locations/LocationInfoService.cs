using ProducingAPI.Core.Domain.DTOs.Entities.Locations.LocationInfo;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Dates;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Locations;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Locations
{
    public class LocationInfoService(ILocationInfoRepository locationInfoRepository,
        ILocationService locationService,
        IAppointmentService appointmentService) : ILocationInfoService
    {
        private readonly ILocationInfoRepository _locationInfoRepository = locationInfoRepository;
        private readonly ILocationService _locationService = locationService;
        private readonly IAppointmentService _appointmentService = appointmentService;

        public async Task<GetLocationInfoDto> GetLocationInfoByIdAsync(int locationInfoId)
        {
            var locationInfo = await _locationInfoRepository.GetByIdAsync(locationInfoId) ??
                throw new Exception("LocationInfo not found");

            return new GetLocationInfoDto
            {
                LocationInfoId = locationInfo.LocationInfoId,
                LocationId = locationInfo.LocationId,
                AppointmentId = locationInfo.AppointmentId.Value
            };
        }

        public async Task<IEnumerable<GetLocationInfoDto>> GetAllLocationInfosAsync()
        {
            var locationInfos = await _locationInfoRepository.GetAllAsync();

            return [.. locationInfos.Select(li => new GetLocationInfoDto
            {
                LocationInfoId = li.LocationInfoId,
                LocationId = li.LocationId,
                AppointmentId = li.AppointmentId.Value
            })];
        }

        public async Task<int> CreateLocationInfoAsync(CreateLocationInfoDto locationInfoDto)
        {
            _ = await _locationService.GetLocationByIdAsync(locationInfoDto.LocationId) ??
                throw new Exception("Location not found");

            //_ = await _appointmentService.GetAppointmentByIdAsync(locationInfoDto.AppointmentId) ??
            //    throw new Exception("Appointment not found");

            var locationInfo = new LocationInfo
            {
                LocationId = locationInfoDto.LocationId,
                AppointmentId = locationInfoDto.AppointmentId
            };

            await _locationInfoRepository.AddAsync(locationInfo);

            return locationInfo.LocationInfoId;
        }

        public async Task UpdateLocationInfoAsync(int locationInfoId, UpdateLocationInfoDto locationInfoDto)
        {
            var locationInfo = await _locationInfoRepository.GetByIdAsync(locationInfoId) ??
                throw new Exception("LocationInfo not found");

            _ = await _locationService.GetLocationByIdAsync(locationInfoDto.LocationId) ??
                throw new Exception("Location not found");

            //_ = await _appointmentService.GetAppointmentByIdAsync(locationInfoDto.AppointmentId) ??
            //    throw new Exception("Appointment not found");

            locationInfo.LocationId = locationInfoDto.LocationId;
            locationInfo.AppointmentId = locationInfoDto.AppointmentId;

            await _locationInfoRepository.UpdateAsync(locationInfo);
        }

        public async Task DeleteLocationInfoAsync(int locationInfoId)
        {
            await _locationInfoRepository.DeleteAsync(locationInfoId);
        }
    }
}
