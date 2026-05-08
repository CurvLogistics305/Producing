using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ModeInfo;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Shipments
{
    public interface IModeInfoService
    {
        Task<int> CreateModeInfoAsync(CreateModeInfoDto modeInfoDto);
        Task DeleteModeInfoAsync(int modeInfoId);
        Task<List<GetModeInfoDto>> GetAllModeInfosAsync();
        Task<GetModeInfoDto> GetModeInfoByIdAsync(int modeInfoId);
        Task UpdateModeInfoAsync(int modeInfoId, UpdateModeInfoDto modeInfoDto);
    }
}
