using ProducingAPI.Core.Domain.DTOs.Entities.Locations.LocationInfo;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Locations
{
    public interface ILocationInfoService
    {
        Task<GetLocationInfoDto> GetLocationInfoByIdAsync(int locationInfoId);
        Task<IEnumerable<GetLocationInfoDto>> GetAllLocationInfosAsync();
        Task<int> CreateLocationInfoAsync(CreateLocationInfoDto locationInfoDto);
        Task UpdateLocationInfoAsync(int locationInfoId, UpdateLocationInfoDto locationInfoDto);
        Task DeleteLocationInfoAsync(int locationInfoId);
    }
}
