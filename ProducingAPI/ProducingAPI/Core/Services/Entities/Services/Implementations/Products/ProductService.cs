using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Currency;
using ProducingAPI.Core.Domain.DTOs.Entities.Products;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Interfaces.Payments;
using ProducingAPI.Core.Services.Entities.Interfaces.Products;
using ProducingAPI.Core.Services.Entities.Interfaces.Products.Metrics;
using ProducingAPI.Core.Services.Entities.Services.Interfaces;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.ContactInfo;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Products;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Products;
using ContactInfoEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation.ContactInfo;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Products
{
    public class ProductService(
            IProductRepository productRepository,
            ICategoryService categoryService,
            IProductStatusService productStatusService,
            IQuantityService quantityService,
            IProductDocumentService productDocumentService,
            IContactInfoService contactInfoService,
            IValueService valueService,
            ICurrencyService currencyService) : IProductService
    {
        private readonly IProductRepository _productRepository = productRepository;
        private readonly ICategoryService _categoryService = categoryService;
        private readonly IProductStatusService _productStatusService = productStatusService;
        private readonly IQuantityService _quantityService = quantityService;
        private readonly IContactInfoService _contactInfoService = contactInfoService;
        private readonly IValueService _valueService = valueService;
        private readonly ICurrencyService _currencyService = currencyService;
        private readonly IProductDocumentService _productDocumentService = productDocumentService;

        public async Task<List<SearchItemDto>> SearchAsync(string query)
        {
            var products = await _productRepository.SearchAsync(query, 10);

            return [.. products.Select(p => new SearchItemDto
            {
                Id = p.ProductId,

                // Main identifier
                Label = !string.IsNullOrEmpty(p.CustomId)
                    ? p.CustomId
                    : p.Name,

                // Context info
                SubLabel =
                    !string.IsNullOrEmpty(p.Name) && !string.IsNullOrEmpty(p.CustomId)
                        ? p.Name
                        : p.ProductStatus?.StatusName ?? p.Category?.Name,

                Type = "Product",

                Route = $"/products/view/{p.ProductId}"
            })];
        }

        public async Task<GetProductDto> GetProductByIdAsync(int productId)
        {
            return await _productRepository.GetProductDetailsAsync(productId);
        }

        public async Task<PaginatedResult<GetProductDto>> GetProductsPaginatedAsync(ProductQueryParameters parameters)
        {
            return await _productRepository.GetProductsPaginatedAsync(parameters);
        }

        //NOTE: TO BE IGNORED
        public async Task<List<GetProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return [.. products.Select(product => new GetProductDto
            {
                ProductId = product.ProductId,
                CustomId = product.CustomId,
                Name = product.Name,
                Description = product.Description,
                Note = product.Note,
                CountryId = product.CountryId,

                CategoryId = product.CategoryId,
                ProductStatusId = product.ProductStatusId,
 
                WeightId = product.WeightId,
                CatchWeightType = product.CatchWeightType,

                IsOrganicCertified = product.IsOrganicCertified,
                OrganicCertificationVerified = product.OrganicCertificationVerified,
                Conventional = product.Conventional,

                ImageUrl = product.ImageUrl,

                CreatedById = product.CreatedById,
                CreatedDate = product.CreatedDate,
                UpdatedById = product.UpdatedById,
                LastUpdatedOn = product.LastUpdatedOn
                //ProductDetailIds = [.. product.ProductDetails.Select(pd => pd.ProductDetailId)],
                //DocumentId = product.DocumentId
                //NOTE: shtine nforeach documetns
                //DocumentIds = documentIds
            })];
        }

        public async Task<int> CreateProductAsync(CreateProductDto productDto)
        {
            var product = new Product
            {
                CustomId = productDto.CustomId,
                Name = productDto.Name,
                Description = productDto.Description,
                Note = productDto.Note,
                CountryId = productDto.CountryId,

                CategoryId = productDto.CategoryId,
                ProductStatusId = productDto.ProductStatusId,

                WeightId = productDto.WeightId,
                CatchWeightType = productDto.CatchWeightType,

                IsOrganicCertified = productDto.IsOrganicCertified,
                OrganicCertificationVerified = productDto.OrganicCertificationVerified,
                Conventional = productDto.Conventional,

                CreatedById = productDto.CreatedById
                //DocumentId = productDto.DocumentId
            };

            await _productRepository.AddAsync(product);

            return product.ProductId;
        }

        public async Task UpdateProductAsync(int productId, UpdateProductDto productDto)
        {
            var product = await _productRepository.GetByIdAsync(productId) ??
                throw new Exception("Product not found");

            product.CustomId = productDto.CustomId;
            product.Name = productDto.Name;
            product.Description = productDto.Description;
            product.Note = productDto.Note;
            product.CountryId = productDto.CountryId;

            product.CategoryId = productDto.CategoryId;
            product.ProductStatusId = productDto.ProductStatusId;

            product.WeightId = productDto.WeightId.Value;
            product.CatchWeightType = productDto.CatchWeightType;
            
            product.IsOrganicCertified = productDto.IsOrganicCertified;
            product.OrganicCertificationVerified = productDto.OrganicCertificationVerified;
            product.Conventional = productDto.Conventional;
            product.ImageUrl = productDto.ImageUrl;

            product.UpdatedById = productDto.UpdatedById;

            //product.DocumentId = productDto.DocumentId;

            await _productRepository.UpdateAsync(product);
        }

        public async Task DeleteProductAsync(int productId)
        {
            await _productRepository.DeleteAsync(productId);
        }

        public async Task<int> CreateCompleteProductAsync(CreateCompleteProductDto dto)
        {
            ArgumentNullException.ThrowIfNull(dto);

            var product = new Product
            {
                CustomId = dto.CustomId,
                Name = dto.Name,
                Description = dto.Description,
                Note = dto.Note,
                CategoryId = dto.CategoryId,
                ProductStatusId = dto.ProductStatusId,
                CountryId = dto.CountryId,

                WeightId = dto.WeightId,
                CatchWeightType = dto.CatchWeightType,

                IsOrganicCertified = dto.IsOrganicCertified,
                OrganicCertificationVerified = dto.OrganicCertificationVerified,
                Conventional = dto.Conventional,

                ImageUrl = dto.ImageUrl,

                CreatedById = dto.CreatedById
            };

            var productId = await _productRepository.AddProductWithRelatedEntitiesAsync(product);//, dimension, value

            //if (dto.DocumentIds != null && dto.DocumentIds.Count != 0)
            //    await _productDocumentService.CreateProductDocumentsAsync(productId, dto.DocumentIds);

            return product.ProductId;
        }
    }
}

//Identification = product.Identification,
//LotNumber = product.LotNumber,
//ShippingName = product.ShippingName,
//LineItemNumber = product.LineItemNumber,
//Nmfc = product.Nmfc,
//NmfcSub = product.NmfcSub,
//Ref = product.Ref,
//HazardClass = product.HazardClass,
//HasExceptions = product.HasExceptions,
//PackingGroup = product.PackingGroup,

//QuantityId = product.QuantityId,
//QtyUnitId = product.QtyUnitId,
//HandlingQuantityId = product.HandlingQuantityId,
//HandlingQtyUnitId = product.HandlingQtyUnitId,
//Unit = product.Unit,
//HandlingUnit = product.HandlingUnit,
//Price = product.Price,
//Currency = product.Currency,
//TotalValue = product.TotalValue,
//ValueId = product.ValueId,
//TemperatureId = product.TemperatureId,
//FreightClassId = product.FreightClassId,
//VolumeId = product.VolumeId,
//DimensionsId = product.DimensionsId,

//CustomerId = product.CustomerId,
//ContactInfoId = product.ContactInfoId,
//LocationId = product.LocationId,
//ShelfLifeId = product.ShelfLifeId,
//TraceabilityId = product.TraceabilityId,
//SpecialConditionId = product.SpecialConditionId,

//var contactInfo = await _contactInfoService.GetContactInfoByIdAsync(dto.ContactInfoId)
//    ?? throw new Exception("ContactInfo not found");

//var dimension = new Dimension
//{
//    Length = dto.Dimensions.Length,
//    Width = dto.Dimensions.Width,
//    Height = dto.Dimensions.Height,
//    Unit = dto.Dimensions.Unit
//};

//int currencyId;
//if (dto.Value.CurrencyId.HasValue)
//    currencyId = dto.Value.CurrencyId.Value;
//else if (dto.Value.Currency != null)
//    currencyId = await _currencyService.GetOrCreateCurrencyAsync(
//        new CreateCurrencyDto
//        {
//            Key = dto.Value.Currency.Key,
//            Value = dto.Value.Currency.Value
//        });
//else
//    throw new ArgumentException("Either CurrencyId or Currency must be provided");

//var value = new Value
//{
//    Amount = dto.Value.Amount,
//    CurrencyId = currencyId
//};

//Identification = product.Identification,
//LotNumber = product.LotNumber,
//ShippingName = product.ShippingName,
//LineItemNumber = product.LineItemNumber,
//Nmfc = product.Nmfc,
//NmfcSub = product.NmfcSub,
//Ref = product.Ref,
//HazardClass = product.HazardClass,
//HasExceptions = product.HasExceptions,
//PackingGroup = product.PackingGroup,
//QuantityId = product.QuantityId,
//QtyUnitId = product.QtyUnitId,
//HandlingQuantityId = product.HandlingQuantityId,
//HandlingQtyUnitId = product.HandlingQtyUnitId,
//Unit = product.Unit,
//HandlingUnit = product.HandlingUnit,
//Price = product.Price,
//Currency = product.Currency,
//TotalValue = product.TotalValue,
//ValueId = product.ValueId,
//TemperatureId = product.TemperatureId,
//FreightClassId = product.FreightClassId,
//VolumeId = product.VolumeId,
//DimensionsId = product.DimensionsId,
//CustomerId = product.CustomerId,
//ContactInfoId = product.ContactInfoId,
//LocationId = product.LocationId,
//ShelfLifeId = product.ShelfLifeId,
//TraceabilityId = product.TraceabilityId,
//SpecialConditionId = product.SpecialConditionId,

//if (dto.QuantityId.HasValue) product.QuantityId = dto.QuantityId.Value;
//if (dto.QtyUnitId.HasValue) product.QtyUnitId = dto.QtyUnitId.Value;
//if (dto.HandlingQuantityId.HasValue) product.HandlingQuantityId = dto.HandlingQuantityId.Value;
//if (dto.HandlingQtyUnitId.HasValue) product.HandlingQtyUnitId = dto.HandlingQtyUnitId.Value;

//Identification = dto.Identification,
//LotNumber = dto.LotNumber,
//ShippingName = dto.ShippingName,
//LineItemNumber = dto.LineItemNumber,
//Nmfc = dto.Nmfc,
//NmfcSub = dto.NmfcSub,
//Ref = dto.Ref,
//HazardClass = dto.HazardClass,
//HasExceptions = dto.HasExceptions,
//PackingGroup = dto.PackingGroup,
//Price = dto.Price,
//CurrencyId = dto.CurrencyId,
//ValueId = dto.ValueId,
//TotalValue = dto.TotalValue,
//TemperatureId = dto.TemperatureId,
//FreightClassId = dto.FreightClassId,
//VolumeId = dto.VolumeId,
//DimensionsId = dto.DimensionsId,

//CustomerId = dto.CustomerId,

//ContactInfoId = contactInfo.ContactInfoId,

//LocationId = dto.LocationId,
//ShelfLifeId = dto.ShelfLifeId,
//TraceabilityId = dto.TraceabilityId,
//SpecialConditionId = dto.SpecialConditionId,

//Identification = productDto.Identification,
//LotNumber = productDto.LotNumber,
//ShippingName = productDto.ShippingName,
//LineItemNumber = productDto.LineItemNumber,
//Nmfc = productDto.Nmfc,
//NmfcSub = productDto.NmfcSub,
//Ref = productDto.Ref,
//HazardClass = productDto.HazardClass,
//HasExceptions = productDto.HasExceptions,
//PackingGroup = productDto.PackingGroup,
//QuantityId = productDto.QuantityId,
//QtyUnitId = productDto.QtyUnitId,
//HandlingQuantityId = productDto.HandlingQuantityId,
//HandlingQtyUnitId = productDto.HandlingQtyUnitId,
//Unit = productDto.Unit,
//HandlingUnit = productDto.HandlingUnit,
//Price = productDto.Price,
//Currency = productDto.Currency,
//TotalValue = productDto.TotalValue,
//ValueId = productDto.ValueId,
//TemperatureId = productDto.TemperatureId,
//FreightClassId = productDto.FreightClassId,
//VolumeId = productDto.VolumeId,
//DimensionsId = productDto.DimensionsId,

//CustomerId = productDto.CustomerId,
//ContactInfoId = productDto.ContactInfoId,
//LocationId = productDto.LocationId,
//ShelfLifeId = productDto.ShelfLifeId,
//TraceabilityId = productDto.TraceabilityId,
//SpecialConditionId = productDto.SpecialConditionId,

//product.Identification = productDto.Identification;
//product.LotNumber = productDto.LotNumber;
//product.ShippingName = productDto.ShippingName;
//product.LineItemNumber = productDto.LineItemNumber;
//product.Nmfc = productDto.Nmfc;
//product.NmfcSub = productDto.NmfcSub;
//product.Ref = productDto.Ref;
//product.HazardClass = productDto.HazardClass;
//product.HasExceptions = productDto.HasExceptions;
//product.PackingGroup = productDto.PackingGroup;

//product.QuantityId = productDto.QuantityId;
//product.QtyUnitId = productDto.QtyUnitId;
//product.HandlingQuantityId = productDto.HandlingQuantityId;
//product.HandlingQtyUnitId = productDto.HandlingQtyUnitId;
//product.Unit = productDto.Unit;
//product.HandlingUnit = productDto.HandlingUnit;
//product.Price = productDto.Price;
//product.Currency = productDto.Currency;
//product.TotalValue = productDto.TotalValue;
//product.ValueId = productDto.ValueId;
//product.TemperatureId = productDto.TemperatureId;
//product.FreightClassId = productDto.FreightClassId;
//product.VolumeId = productDto.VolumeId;
//product.DimensionsId = productDto.DimensionsId;

//product.CustomerId = productDto.CustomerId;
//product.ContactInfoId = productDto.ContactInfoId;
//product.LocationId = productDto.LocationId;
//product.ShelfLifeId = productDto.ShelfLifeId;
//product.TraceabilityId = productDto.TraceabilityId;
//product.SpecialConditionId = productDto.SpecialConditionId;
