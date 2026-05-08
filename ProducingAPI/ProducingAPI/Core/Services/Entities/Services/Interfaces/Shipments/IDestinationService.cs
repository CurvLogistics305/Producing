using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Detination;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IDestinationService
    {
        Task<int> CreateDestinationAsync(CreateDestinationDto destinationDto);
        Task DeleteDestinationAsync(int destinationId);
        Task<List<GetDestinationDto>> GetAllDestinationsAsync();
        Task<GetDestinationDto> GetDestinationByIdAsync(int destinationId);
        Task UpdateDestinationAsync(int destinationId, UpdateDestinationDto destinationDto);
    }
}
