using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.HoldCodeVariant;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory
{
    public interface IHoldCodeVariantService
    {
        Task<int> CreateHoldCodeVariantAsync(CreateHoldCodeVariantDto holdCodeVariantDto);
        Task DeleteHoldCodeVariantAsync(int holdCodeVariantId);
        Task<List<GetHoldCodeVariantDto>> GetAllHoldCodeVariantsAsync();
        Task<GetHoldCodeVariantDto> GetHoldCodeVariantByIdAsync(int holdCodeVariantId);
        Task UpdateHoldCodeVariantAsync(int holdCodeVariantId, UpdateHoldCodeVariantDto holdCodeVariantDto);
    }
}
