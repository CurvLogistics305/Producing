using ProducingAPI.Core.Domain.DTOs.Entities.Locations.GPS;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Locations
{
    public interface IGPSService
    {
        Task<List<GetGPSDto>> GetAllGpsAsync();
        Task<GetGPSDto> GetGpsByIdAsync(int gpsId);
        Task UpdateGpsAsync(int gpsId, UpdateGPSDto gpsDto);
        Task<int> CreateGpsAsync(CreateGPSDto gpsDto);
        Task DeleteGpsAsync(int gpsId);
    }
}
