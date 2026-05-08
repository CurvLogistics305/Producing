using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingStatus;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface IRoutingStatusService
    {
        Task<int> CreateRoutingStatusAsync(CreateRoutingStatusDto routingStatusDto);
        Task DeleteRoutingStatusAsync(int routingStatusId);
        Task<List<GetRoutingStatusDto>> GetAllRoutingStatusesAsync();
        Task<GetRoutingStatusDto> GetRoutingStatusByIdAsync(int routingStatusId);
        Task UpdateRoutingStatusAsync(int routingStatusId, UpdateRoutingStatusDto routingStatusDto);
    }
}
