using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.HoldCode;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory
{
    public interface IHoldCodeService
    {
        Task<int> CreateHoldCodeAsync(CreateHoldCodeDto holdCodeDto);
        Task DeleteHoldCodeAsync(int holdCodeId);
        Task<List<GetHoldCodeDto>> GetAllHoldCodesAsync();
        Task<GetHoldCodeDto> GetHoldCodeByIdAsync(int holdCodeId);
        Task UpdateHoldCodeAsync(int holdCodeId, UpdateHoldCodeDto holdCodeDto);
    }
}
