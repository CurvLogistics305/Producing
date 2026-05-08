using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Transportation;

namespace ProducingAPI.Core.Services.Entities.Services.Interfaces.Shipments
{
    public interface ITransportationService
    {
        Task<int> CreateTransportationAsync(CreateTransportationDto transportationDto);
        Task DeleteTransportationAsync(int transportationId);
        Task<List<GetTransportationDto>> GetAllTransportationsAsync();
        Task<GetTransportationDto> GetTransportationByIdAsync(int transportationId);
        Task UpdateTransportationAsync(int transportationId, UpdateTransportationDto transportationDto);
    }
}
