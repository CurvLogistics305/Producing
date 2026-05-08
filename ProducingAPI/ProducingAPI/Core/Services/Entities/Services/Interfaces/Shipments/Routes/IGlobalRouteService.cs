using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.GlobalRoute;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface IGlobalRouteService
    {
        Task<int> CreateGlobalRouteAsync(CreateGlobalRouteDto globalRouteDto);
        Task DeleteGlobalRouteAsync(int globalRouteId);
        Task<List<GetGlobalRouteDto>> GetAllGlobalRoutesAsync();
        Task<GetGlobalRouteDto> GetGlobalRouteByIdAsync(int globalRouteId);
        Task UpdateGlobalRouteAsync(int globalRouteId, UpdateGlobalRouteDto globalRouteDto);
    }
}
