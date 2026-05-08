using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RoutingSequence;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments.Routes
{
    public interface IRoutingSequenceService
    {
        Task<int> CreateRoutingSequenceAsync(CreateRoutingSequenceDto routingSequenceDto);
        Task DeleteRoutingSequenceAsync(int routingSequenceId);
        Task<List<GetRoutingSequenceDto>> GetAllRoutingSequencesAsync();
        Task<GetRoutingSequenceDto> GetRoutingSequenceByIdAsync(int routingSequenceId);
        Task UpdateRoutingSequenceAsync(int routingSequenceId, UpdateRoutingSequenceDto routingSequenceDto);
    }
}
