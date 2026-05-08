using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.HoldCodeVariant;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Inventory;

namespace ProducingAPI.Core.Services.Entities.Implementations.Products.Inventory
{
    public class HoldCodeVariantService(
        IHoldCodeVariantRepository holdCodeVariantRepository,
        IHoldCodeService holdCodeService,
        IInventoryService inventoryService,
        IQuantityService quantityService,
        IWeightService weightService) : IHoldCodeVariantService
    {
        private readonly IHoldCodeVariantRepository _holdCodeVariantRepository = holdCodeVariantRepository;
        private readonly IHoldCodeService _holdCodeService = holdCodeService;
        private readonly IInventoryService _inventoryService = inventoryService;
        private readonly IQuantityService _quantityService = quantityService;
        private readonly IWeightService _weightService = weightService;

        public async Task<GetHoldCodeVariantDto> GetHoldCodeVariantByIdAsync(int holdCodeVariantId)
        {
            var holdCodeVariant = await _holdCodeVariantRepository.GetByIdAsync(holdCodeVariantId);

            return holdCodeVariant == null
                ? throw new Exception("HoldCodeVariant not found")
                : new GetHoldCodeVariantDto
                {
                    HoldCodeVariantId = holdCodeVariant.HoldCodeVariantId,
                    Qty = holdCodeVariant.Qty,
                    HoldCodeId = holdCodeVariant.HoldCodeId,
                    QtyUnitIds = holdCodeVariant.QtyUnits.Select(qty => qty.QuantityId).ToList(),
                    WeightIds = holdCodeVariant.Weights.Select(weight => weight.WeightId).ToList()
                };
        }

        public async Task<List<GetHoldCodeVariantDto>> GetAllHoldCodeVariantsAsync()
        {
            var holdCodeVariants = await _holdCodeVariantRepository.GetAllAsync();

            return holdCodeVariants.Select(hcv => new GetHoldCodeVariantDto
            {
                HoldCodeVariantId = hcv.HoldCodeVariantId,
                Qty = hcv.Qty,
                HoldCodeId = hcv.HoldCodeId,
                QtyUnitIds = hcv.QtyUnits.Select(qty => qty.QuantityId).ToList(),
                WeightIds = hcv.Weights.Select(weight => weight.WeightId).ToList()
            }).ToList();
        }

        public async Task<int> CreateHoldCodeVariantAsync(CreateHoldCodeVariantDto holdCodeVariantDto)
        {
            var holdCode = await _holdCodeService.GetHoldCodeByIdAsync(holdCodeVariantDto.HoldCodeId)
                ?? throw new Exception("HoldCode not found");

            var inventory = await _inventoryService.GetInventoryByIdAsync(holdCodeVariantDto.InventoryId)
                ?? throw new Exception("Inventory not found");

            foreach (var qtyUnitId in holdCodeVariantDto.QtyUnitIds)
            {
                var qtyExists = await _quantityService.GetQuantityByIdAsync(qtyUnitId)
                    ?? throw new Exception($"Quantity unit with ID {qtyUnitId} not found");
            }

            foreach (var weightId in holdCodeVariantDto.WeightIds)
            {
                var weightExists = await _weightService.GetWeightByIdAsync(weightId)
                    ?? throw new Exception($"Weight with ID {weightId} not found");
            }

            var holdCodeVariant = new HoldCodeVariant
            {
                Qty = holdCodeVariantDto.Qty,
                HoldCodeId = holdCode.HoldCodeId,
                InventoryId = inventory.InventoryId,
                QtyUnits = holdCodeVariantDto.QtyUnitIds.Select(id => new Quantity { QuantityId = id }).ToList(),
                Weights = holdCodeVariantDto.WeightIds.Select(id => new Weight { WeightId = id }).ToList()
            };

            await _holdCodeVariantRepository.AddAsync(holdCodeVariant);

            return holdCodeVariant.HoldCodeVariantId;
        }

        public async Task UpdateHoldCodeVariantAsync(int holdCodeVariantId, UpdateHoldCodeVariantDto holdCodeVariantDto)
        {
            var holdCodeVariant = await _holdCodeVariantRepository.GetByIdAsync(holdCodeVariantId)
                ?? throw new Exception("HoldCodeVariant not found");

            var holdCodeExists = await _holdCodeService.GetHoldCodeByIdAsync(holdCodeVariantDto.HoldCodeId)
                ?? throw new Exception("HoldCode not found");

            var inventory = await _inventoryService.GetInventoryByIdAsync(holdCodeVariantDto.InventoryId)
                ?? throw new Exception("Inventory not found");

            foreach (var qtyUnitId in holdCodeVariantDto.QtyUnitIds)
            {
                var qtyExists = await _quantityService.GetQuantityByIdAsync(qtyUnitId)
                    ?? throw new Exception($"Quantity unit with ID {qtyUnitId} not found");
            }

            foreach (var weightId in holdCodeVariantDto.WeightIds)
            {
                var weightExists = await _weightService.GetWeightByIdAsync(weightId)
                    ?? throw new Exception($"Weight with ID {weightId} not found");
            }

            holdCodeVariant.Qty = holdCodeVariantDto.Qty;
            holdCodeVariant.HoldCodeId = holdCodeVariantDto.HoldCodeId;
            holdCodeVariant.InventoryId = inventory.InventoryId;
            holdCodeVariant.QtyUnits = holdCodeVariantDto.QtyUnitIds.Select(id => new Quantity { QuantityId = id }).ToList();
            holdCodeVariant.Weights = holdCodeVariantDto.WeightIds.Select(id => new Weight { WeightId = id }).ToList();

            await _holdCodeVariantRepository.UpdateAsync(holdCodeVariant);
        }

        public async Task DeleteHoldCodeVariantAsync(int holdCodeVariantId)
        {
            await _holdCodeVariantRepository.DeleteAsync(holdCodeVariantId);
        }
    }
}
