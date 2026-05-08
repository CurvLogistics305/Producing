using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.Variant;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory
{
    public interface IVariantService
    {
        Task<int> CreateVariantAsync(CreateVariantDto variantDto);
        Task DeleteVariantAsync(int variantId);
        Task<List<GetVariantDto>> GetAllVariantsAsync();
        Task<GetVariantDto> GetVariantByIdAsync(int variantId);
        Task UpdateVariantAsync(int variantId, UpdateVariantDto variantDto);
    }
}
