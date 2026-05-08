using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RouteStep;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface IRouteStepService
    {
        Task<int> CreateRouteStepAsync(CreateRouteStepDto routeStepDto);
        Task DeleteRouteStepAsync(int routeStepId);
        Task<List<GetRouteStepDto>> GetAllRouteStepsAsync();
        Task<GetRouteStepDto> GetRouteStepByIdAsync(int routeStepId);
        Task UpdateRouteStepAsync(int routeStepId, UpdateRouteStepDto routeStepDto);
    }
}
