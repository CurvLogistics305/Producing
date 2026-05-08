using ProducingAPI.Core.Domain.DTOs.Entities.Locations.GPS;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Locations;

namespace ProducingAPI.Core.Services.Entities.Implementations.Locations
{
    public class GPSService(IGPSRepository gpsRepository) : IGPSService
    {
        private readonly IGPSRepository _gpsRepository = gpsRepository;

        public async Task<GetGPSDto> GetGpsByIdAsync(int gpsId)
        {
            var gps = await _gpsRepository.GetByIdAsync(gpsId) ?? throw new Exception("Gps record not found");

            return new GetGPSDto
            {
                GpsId = gps.GpsId,
                Lon = gps.Lon,
                Lat = gps.Lat
            };
        }

        public async Task<List<GetGPSDto>> GetAllGpsAsync()
        {
            var gps = await _gpsRepository.GetAllAsync();

            return gps.Select(g => new GetGPSDto
            {
                GpsId = g.GpsId,
                Lon = g.Lon,
                Lat = g.Lat
            }).ToList();
        }

        public async Task<int> CreateGpsAsync(CreateGPSDto gpsDto)
        {
            var gps = new Gps
            {
                Lon = gpsDto.Lon,
                Lat = gpsDto.Lat
            };

            await _gpsRepository.AddAsync(gps);

            return gps.GpsId;
        }

        public async Task UpdateGpsAsync(int gpsId, UpdateGPSDto gpsDto)
        {
            var gps = await _gpsRepository.GetByIdAsync(gpsId) ?? throw new Exception("Gps record not found");

            gps.Lon = gpsDto.Lon;
            gps.Lat = gpsDto.Lat;

            await _gpsRepository.UpdateAsync(gps);
        }

        public async Task DeleteGpsAsync(int gpsId)
        {
            await _gpsRepository.DeleteAsync(gpsId);
        }
    }
}
