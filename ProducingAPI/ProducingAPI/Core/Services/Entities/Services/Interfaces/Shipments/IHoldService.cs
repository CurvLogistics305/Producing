using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Hold;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IHoldService
    {
        Task<string> CreateHoldAsync(CreateHoldDto holdDto);
        Task DeleteHoldAsync(string holdId);
        Task<List<GetHoldDto>> GetAllHoldsAsync();
        Task<GetHoldDto> GetHoldByIdAsync(string holdId);
        Task UpdateHoldAsync(string holdId, UpdateHoldDto holdDto);
    }
}
