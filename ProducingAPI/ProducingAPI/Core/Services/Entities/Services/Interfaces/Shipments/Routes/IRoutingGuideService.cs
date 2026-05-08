using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingGuide;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface IRoutingGuideService
    {
        Task<int> CreateRoutingGuideAsync(CreateRoutingGuideDto routingGuideDto);
        Task DeleteRoutingGuideAsync(int routingGuideId);
        Task<List<GetRoutingGuideDto>> GetAllRoutingGuidesAsync();
        Task<GetRoutingGuideDto> GetRoutingGuideByIdAsync(int routingGuideId);
        Task UpdateRoutingGuideAsync(int routingGuideId, UpdateRoutingGuideDto routingGuideDto);
    }
}
