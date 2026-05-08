using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.Variant;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Inventory;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Inventory
{
    public class VariantService(
            IVariantRepository variantRepository,
            IWeightService weightService) : IVariantService
    {
        private readonly IVariantRepository _variantRepository = variantRepository;
        private readonly IWeightService _weightService = weightService;

        public async Task<GetVariantDto> GetVariantByIdAsync(int variantId)
        {
            var variant = await _variantRepository.GetByIdAsync(variantId);

            return variant == null
                ? throw new Exception("Variant not found")
                : new GetVariantDto
                {
                    VariantId = variant.VariantId,
                    Qty = variant.Qty,
                    Type = variant.Type,
                    QtyType = variant.QtyType,
                    Deleted = variant.Deleted,
                    WeightId = variant.WeightId
                };
        }

        public async Task<List<GetVariantDto>> GetAllVariantsAsync()
        {
            var variants = await _variantRepository.GetAllAsync();

            return variants.Select(v => new GetVariantDto
            {
                VariantId = v.VariantId,
                Qty = v.Qty,
                Type = v.Type,
                QtyType = v.QtyType,
                Deleted = v.Deleted,
                WeightId = v.WeightId
            }).ToList();
        }

        public async Task<int> CreateVariantAsync(CreateVariantDto variantDto)
        {
            if (variantDto.WeightId.HasValue)
                _ = await _weightService.GetWeightByIdAsync(variantDto.WeightId.Value)
                    ?? throw new Exception("Weight not found");

            var variant = new Variant
            {
                Qty = variantDto.Qty,
                Type = variantDto.Type,
                QtyType = variantDto.QtyType,
                WeightId = variantDto.WeightId,
                Deleted = false
            };

            await _variantRepository.AddAsync(variant);

            return variant.VariantId;
        }

        public async Task UpdateVariantAsync(int variantId, UpdateVariantDto variantDto)
        {
            var variant = await _variantRepository.GetByIdAsync(variantId) ??
                throw new Exception("Variant not found");

            if (variantDto.WeightId.HasValue)
                _ = await _weightService.GetWeightByIdAsync(variantDto.WeightId.Value)
                    ?? throw new Exception("Weight not found");

            variant.Qty = variantDto.Qty;
            variant.Type = variantDto.Type;
            variant.QtyType = variantDto.QtyType;
            variant.WeightId = variantDto.WeightId; // Corrected assignment
            variant.Deleted = variantDto.Deleted;

            await _variantRepository.UpdateAsync(variant);
        }

        public async Task DeleteVariantAsync(int variantId)
        {
            await _variantRepository.DeleteAsync(variantId);
        }
    }
}
