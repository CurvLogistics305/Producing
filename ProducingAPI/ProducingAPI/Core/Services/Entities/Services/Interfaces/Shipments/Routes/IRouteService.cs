using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface IRouteService
    {
        Task<int> CreateRouteAsync(CreateRouteDto routeDto);
        Task DeleteRouteAsync(int routeId);
        Task<List<GetRouteDto>> GetAllRoutesAsync();
        Task<GetRouteDto> GetRouteByIdAsync(int routeId);
        Task UpdateRouteAsync(int routeId, UpdateRouteDto routeDto);
    }
}
