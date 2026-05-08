using ProducingAPI.Core.Domain.DTOs.Entities.Carrier.Mode;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Carriers
{
    public interface IModeService
    {
        Task<int> CreateModeAsync(CreateModeDto modeDto);
        Task DeleteModeAsync(int modeId);
        Task<List<GetModeDto>> GetAllModesAsync();
        Task<GetModeDto> GetModeByIdAsync(int modeId);
        Task UpdateModeAsync(int modeId, UpdateModeDto modeDto);
    }
}
