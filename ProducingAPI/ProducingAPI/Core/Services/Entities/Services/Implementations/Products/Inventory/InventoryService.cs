using ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;
using ProducingAPI.Core.Services.Entities.Interfaces.Locations;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Inventory;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Customers;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Products.Inventory;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Products.Inventory
{
    public class InventoryService(
            IInventoryRepository inventoryRepository,
            ICustomerService customerService,
            ILocationService locationService,
            IProductService productService
            //,
            //IInventoryDateService inventoryDateService,
            //IVariantService variantService,
            //IHoldCodeVariantService holdCodeVariantService
            ) : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository = inventoryRepository;
        private readonly ICustomerService _customerService = customerService;
        private readonly ILocationService _locationService = locationService;
        private readonly IProductService _productService = productService;
        //NOTE: prit, ndreqe posht te Update
        //private readonly IInventoryDateService _inventoryDateService = inventoryDateService;
        //private readonly IVariantService _variantService = variantService;
        //private readonly IHoldCodeVariantService _holdCodeVariantService = holdCodeVariantService;

        public async Task<GetInventoryDto> GetInventoryByIdAsync(int inventoryId)
        {
            var inventory = await _inventoryRepository.GetByIdAsync(inventoryId);

            return inventory == null
                ? throw new Exception("Inventory not found")
                : new GetInventoryDto
                {
                    InventoryId = inventory.InventoryId,
                    CustomId = inventory.CustomId,
                    Deleted = inventory.Deleted,
                    LotNumber = inventory.LotNumber,
                    IsDepleted = inventory.IsDepleted,
                    LotCode = inventory.LotCode,
                    LotLocation = inventory.LotLocation,
                    QualityCode = inventory.QualityCode,
                    CustomerId = inventory.CustomerId,
                    LocationId = inventory.LocationId,
                    ProductId = inventory.ProductId,
                    InventoryDateIds = inventory.InventoryDates.Select(d => d.InventoryDateId).ToList(),
                    VariantIds = inventory.Variants.Select(v => v.VariantId).ToList(),
                    HoldCodeVariantIds = inventory.HoldCodeVariants.Select(hcv => hcv.HoldCodeVariantId).ToList()
                };
        }

        public async Task<List<GetInventoryDto>> GetAllInventoriesAsync()
        {
            var inventories = await _inventoryRepository.GetAllAsync();
            return inventories.Select(i => new GetInventoryDto
            {
                InventoryId = i.InventoryId,
                CustomId = i.CustomId,
                Deleted = i.Deleted,
                LotNumber = i.LotNumber,
                IsDepleted = i.IsDepleted,
                LotCode = i.LotCode,
                LotLocation = i.LotLocation,
                QualityCode = i.QualityCode,
                CustomerId = i.CustomerId,
                LocationId = i.LocationId,
                ProductId = i.ProductId,
                InventoryDateIds = i.InventoryDates.Select(d => d.InventoryDateId).ToList(),
                VariantIds = i.Variants.Select(v => v.VariantId).ToList(),
                HoldCodeVariantIds = i.HoldCodeVariants.Select(hcv => hcv.HoldCodeVariantId).ToList()
            }).ToList();
        }

        public async Task<int> CreateInventoryAsync(CreateInventoryDto inventoryDto)
        {
            // Validate related entities using their IDs
            var customer = await _customerService.GetCustomerByIdAsync(inventoryDto.CustomerId)
                ?? throw new Exception("Customer not found");

            var location = await _locationService.GetLocationByIdAsync(inventoryDto.LocationId)
                ?? throw new Exception("Location not found");

            var product = await _productService.GetProductByIdAsync(inventoryDto.ProductId)
                ?? throw new Exception("Product not found");

            var inventory = new Domain.Entities.BusinessEntity.Products.ProductInventory.Inventory
            {
                CustomId = inventoryDto.CustomId,
                LotNumber = inventoryDto.LotNumber,
                IsDepleted = inventoryDto.IsDepleted,
                LotCode = inventoryDto.LotCode,
                LotLocation = inventoryDto.LotLocation,
                QualityCode = inventoryDto.QualityCode,
                CustomerId = customer.CustomerId,
                LocationId = location.LocationId,
                ProductId = product.ProductId,
                InventoryDates = inventoryDto.InventoryDateIds?.Select(id => new InventoryDate { InventoryDateId = id }).ToList(),
                Variants = inventoryDto.VariantIds?.Select(id => new Variant { VariantId = id }).ToList(),
                HoldCodeVariants = inventoryDto.HoldCodeVariantIds?.Select(id => new HoldCodeVariant { HoldCodeVariantId = id }).ToList()
            };

            await _inventoryRepository.AddAsync(inventory);

            return inventory.InventoryId;
        }

        public async Task UpdateInventoryAsync(int inventoryId, UpdateInventoryDto inventoryDto)
        {
            var inventory = await _inventoryRepository.GetByIdAsync(inventoryId)
                ?? throw new Exception("Inventory not found");

            var customer = await _customerService.GetCustomerByIdAsync(inventoryDto.CustomerId);
            var location = await _locationService.GetLocationByIdAsync(inventoryDto.LocationId);
            var product = await _productService.GetProductByIdAsync(inventoryDto.ProductId);

            inventory.CustomId = inventoryDto.CustomId;
            inventory.LotNumber = inventoryDto.LotNumber;
            inventory.IsDepleted = inventoryDto.IsDepleted;
            inventory.LotCode = inventoryDto.LotCode;
            inventory.LotLocation = inventoryDto.LotLocation;
            inventory.QualityCode = inventoryDto.QualityCode;
            inventory.CustomerId = customer?.CustomerId ?? inventory.CustomerId;
            inventory.LocationId = location?.LocationId ?? inventory.LocationId;
            inventory.ProductId = product?.ProductId ?? inventory.ProductId;
            inventory.Deleted = inventoryDto.Deleted;

            // Update related entities if IDs are provided
            //inventory.InventoryDates = inventoryDto.InventoryDateIds != null
            //    ? await _inventoryDateService.GetInventoryDateByIdAsync(inventoryDto.InventoryDateIds)
            //    : inventory.InventoryDates;

            //inventory.Variants = inventoryDto.VariantIds != null
            //    ? await _variantService.GetVariantByIdAsync(inventoryDto.VariantIds)
            //    : inventory.Variants;

            //inventory.HoldCodeVariants = inventoryDto.HoldCodeVariantIds != null
            //    ? await _holdCodeVariantService.GetHoldCodeVariantByIdAsync(inventoryDto.HoldCodeVariantIds)
            //    : inventory.HoldCodeVariants;

            // Update InventoryDates if IDs are provided
            //if (inventoryDto.InventoryDateIds != null)
            //{
            //    inventory.InventoryDates = [];
            //    foreach (var id in inventoryDto.InventoryDateIds)
            //    {
            //        var inventoryDate = await _inventoryDateService.GetInventoryDateByIdAsync(id);
            //        if (inventoryDate != null)
            //            inventory.InventoryDates.Add(inventoryDate);
            //    }
            //}

            //// Update Variants if IDs are provided
            //if (inventoryDto.VariantIds != null)
            //{
            //    inventory.Variants = new List<Variant>();
            //    foreach (var id in inventoryDto.VariantIds)
            //    {
            //        var variant = await _variantService.GetVariantByIdAsync(id);
            //        if (variant != null)
            //        {
            //            inventory.Variants.Add(variant);
            //        }
            //    }
            //}

            //// Update HoldCodeVariants if IDs are provided
            //if (inventoryDto.HoldCodeVariantIds != null)
            //{
            //    inventory.HoldCodeVariants = new List<HoldCodeVariant>();
            //    foreach (var id in inventoryDto.HoldCodeVariantIds)
            //    {
            //        var holdCodeVariant = await _holdCodeVariantService.GetHoldCodeVariantByIdAsync(id);
            //        if (holdCodeVariant != null)
            //        {
            //            inventory.HoldCodeVariants.Add(holdCodeVariant);
            //        }
            //    }
            //}

            await _inventoryRepository.UpdateAsync(inventory);
        }

        public async Task DeleteInventoryAsync(int inventoryId)
        {
            await _inventoryRepository.DeleteAsync(inventoryId);
        }
    }
}