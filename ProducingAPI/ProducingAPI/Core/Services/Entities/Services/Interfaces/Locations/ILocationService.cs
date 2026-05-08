using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Locations
{
    public interface ILocationService
    {
        Task<GetLocationDto> GetLocationByIdAsync(int locationId);
        Task<PaginatedResult<GetLocationDto>> GetLocationsPaginatedAsync(LocationQueryParameters parameters);
        Task<List<GetLocationDto>> GetAllLocationsAsync();
        Task<int> CreateLocationAsync(CreateLocationDto locationDto);
        Task UpdateLocationAsync(int locationId, UpdateLocationDto locationDto);
        Task DeleteLocationAsync(int locationId);
    }
}
