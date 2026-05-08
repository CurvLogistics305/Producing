using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Origin;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IOriginService
    {
        Task<int> CreateOriginAsync(CreateOriginDto originDto);
        Task DeleteOriginAsync(int originId);
        Task<List<GetOriginDto>> GetAllOriginsAsync();
        Task<GetOriginDto> GetOriginByIdAsync(int originId);
        Task UpdateOriginAsync(int originId, UpdateOriginDto originDto);
    }
}
