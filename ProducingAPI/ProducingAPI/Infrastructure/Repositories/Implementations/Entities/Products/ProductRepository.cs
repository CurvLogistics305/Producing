using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Category;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Country;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Value;
using ProducingAPI.Core.Domain.DTOs.Entities.Products;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.FreightClass;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Dimension;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.QtyUnit;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Quantity;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Volume;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Weight;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Package.Traceability;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.ShelfLife;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.SpecialCondition;
using ProducingAPI.Core.Domain.DTOs.Entities.Temperatures;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Products;
using System.Linq.Expressions;
using static ProducingAPI.Infrastructure.Extensions.NestedObjectSelectors.NestedObjectSelectorExtensions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Products
{
    public class ProductRepository(ApplicationDbContext context) : BaseRepository<Product>(context), IProductRepository
    {
        public async Task<List<Product>> SearchAsync(string query, int take = 5)
        {
            if (string.IsNullOrWhiteSpace(query))
                return [];

            var term = query.Trim();

            return await _context.Products
                .Where(p =>
                    (p.CustomId != null && p.CustomId.Contains(term)) ||
                    (p.Name != null && p.Name.Contains(term)) ||

                    (p.ProductStatus != null && p.ProductStatus.StatusName.Contains(term)) ||
                    (p.Category != null && p.Category.Name.Contains(term)) ||

                    (p.CreatedBy != null &&
                        ((p.CreatedBy.FirstName + " " + p.CreatedBy.LastName).Contains(term) ||
                         p.CreatedBy.Email.Contains(term)))
                )
                .OrderBy(p => p.Name)
                .Take(take)
                .ToListAsync();
        }

        public async Task<GetProductDto> GetProductDetailsAsync(int productId)
        {
            return await _context.Products
                .AsNoTracking()
                .Where(p => p.ProductId == productId)
                .Select(p => new GetProductDto
                {
                    ProductId = p.ProductId,
                    CustomId = p.CustomId,
                    Name = p.Name,
                    Description = p.Description,
                    Note = p.Note,

                    CountryId = p.CountryId,
                    Country = p.Country == null ? null : new GetCountryDto
                    {
                        CountryId = p.Country.CountryId,
                        CountryName = p.Country.CountryName,
                        CountryCode = p.Country.CountryCode,
                        PhoneCode = p.Country.PhoneCode
                    },

                    ProductStatusId = p.ProductStatusId,
                    ProductStatus = p.ProductStatus == null ? null : new GetProductStatusDto
                    {
                        ProductStatusId = p.ProductStatus.ProductStatusId,
                        StatusName = p.ProductStatus.StatusName,
                        Notes = p.ProductStatus.Notes
                    },

                    CategoryId = p.CategoryId,
                    Category = p.Category == null ? null : new GetCategoryDto
                    {
                        CategoryId = p.Category.CategoryId,
                        Name = p.Category.Name
                    },

                    WeightId = p.WeightId,
                    Weight = p.Weight == null ? null : new GetWeightDto
                    {
                        WeightId = p.Weight.WeightId,
                        WeightType = p.Weight.WeightType,
                        Net = p.Weight.Net,
                        Gross = p.Weight.Gross,
                        Unit = p.Weight.Unit,
                        Amount = p.Weight.Amount
                    },

                    CatchWeightType = p.CatchWeightType,

                    IsOrganicCertified = p.IsOrganicCertified,
                    OrganicCertificationVerified = p.OrganicCertificationVerified,
                    Conventional = p.Conventional,

                    ImageUrl = p.ImageUrl,

                    ProductDetailIds = p.ProductDetails
                        .Select(d => d.ProductDetailId)
                        .ToList(),

                    // BaseEntity
                    CreatedDate = p.CreatedDate,
                    LastUpdatedOn = p.LastUpdatedOn,

                    CreatedById = p.CreatedById,
                    CreatedBy = p.CreatedBy == null ? null : new GetUserDto
                    {
                        UserId = p.CreatedBy.UserId,
                        FirstName = p.CreatedBy.FirstName,
                        LastName = p.CreatedBy.LastName,
                        Email = p.CreatedBy.Email,
                        Title = p.CreatedBy.Title,
                        AvatarUrl = p.CreatedBy.AvatarUrl
                    },

                    UpdatedById = p.UpdatedById,
                    UpdatedBy = p.UpdatedBy == null ? null : new GetUserDto
                    {
                        UserId = p.UpdatedBy.UserId,
                        FirstName = p.UpdatedBy.FirstName,
                        LastName = p.UpdatedBy.LastName,
                        Email = p.UpdatedBy.Email,
                        Title = p.UpdatedBy.Title,
                        AvatarUrl = p.UpdatedBy.AvatarUrl
                    }
                })
                .FirstOrDefaultAsync()
                ?? throw new Exception("Product not found");
        }

        public async Task<PaginatedResult<GetProductDto>> GetProductsPaginatedAsync(ProductQueryParameters parameters)
        {
            // 1) Build base query
            var query = _context.Products.AsQueryable();

            // 2) Apply entity-specific filters
            // (uncomment or add filters you need)
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();

                query = query.Where(p =>
                    p.CustomId.ToLower().Contains(term) ||
                    p.Name.ToLower().Contains(term) ||
                    p.Description.ToLower().Contains(term) ||
                    p.Note.ToLower().Contains(term) ||
                    p.CatchWeightType.ToLower().Contains(term) ||
                    (p.Country != null && p.Country.CountryName.ToLower().Contains(term)) ||
                    (p.Category != null && p.Category.Name.ToLower().Contains(term)) ||
                    (p.ProductStatus != null && p.ProductStatus.StatusName.ToLower().Contains(term)) ||
                    (p.CreatedBy != null && (p.CreatedBy.FirstName + " " + p.CreatedBy.LastName).ToLower().Contains(term)) ||
                    (p.UpdatedBy != null && (p.UpdatedBy.FirstName + " " + p.UpdatedBy.LastName).ToLower().Contains(term))
                );
            }

            if (!string.IsNullOrWhiteSpace(parameters.CustomId))
                query = query.Where(p => p.CustomId.Contains(parameters.CustomId));

            if (!string.IsNullOrWhiteSpace(parameters.Name))
                query = query.Where(p => p.Name.Contains(parameters.Name));

            if (!string.IsNullOrWhiteSpace(parameters.Description))
                query = query.Where(p => p.Description.Contains(parameters.Description));

            if (!string.IsNullOrWhiteSpace(parameters.Note))
                query = query.Where(p => p.Note.Contains(parameters.Note));

            if (parameters.ProductStatusId.HasValue)
                query = query.Where(p => p.ProductStatusId == parameters.ProductStatusId.Value);

            if (parameters.CategoryId.HasValue && parameters.CategoryId.Value > 0)
                query = query.Where(p => p.CategoryId == parameters.CategoryId.Value);

            if (parameters.CountryId.HasValue && parameters.CountryId.Value > 0)
                query = query.Where(p => p.CountryId == parameters.CountryId.Value);

            if (!string.IsNullOrWhiteSpace(parameters.CatchWeightType))
                query = query.Where(p => p.CatchWeightType.Contains(parameters.CatchWeightType));

            if (parameters.IsOrganicCertified.HasValue)
                query = query.Where(p => p.IsOrganicCertified == parameters.IsOrganicCertified.Value);

            if (parameters.OrganicCertificationVerified.HasValue)
                query = query.Where(p => p.OrganicCertificationVerified == parameters.OrganicCertificationVerified.Value);

            // 3) Define your allowed sort fields
            var sortMap = new Dictionary<string, Expression<Func<Product, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["CustomId"] = p => p.CustomId,
                ["Name"] = p => p.Name,

                //["LotNumber"] = p => p.LotNumber,
                ["CategoryId"] = p => p.CategoryId,
                ["ProductStatusId"] = p => p.ProductStatusId,

                ["CatchWeightType"] = p => p.CatchWeightType,
                //["Price"] = p => p.Price,
                //["TotalValue"] = p => p.TotalValue,
                //["HasExceptions"] = p => p.HasExceptions,

                ["IsOrganicCertified"] = p => p.IsOrganicCertified,
                ["OrganicCertificationVerified"] = p => p.OrganicCertificationVerified,

                ["CreatedBy"] = p => p.CreatedBy.FirstName + " " + p.CreatedBy.LastName,
                ["UpdatedBy"] = p => p.UpdatedBy.LastName ?? string.Empty,
                ["Country"] = p => p.Country.CountryName ?? string.Empty,
                ["CreatedDate"] = p => p.CreatedDate,
                ["LastUpdatedOn"] = p => p.LastUpdatedOn,
                ["ProductStatus"] = p => p.ProductStatus.StatusName ?? string.Empty
            };

            // 4) Projection into your DTO
            Expression<Func<Product, GetProductDto>> projection = p => new GetProductDto
            {
                ProductId = p.ProductId,
                CustomId = p.CustomId,
                Name = p.Name,
                Description = p.Description,
                Note = p.Note,

                CountryId = p.CountryId,
                Country = p.Country == null ? null : new GetCountryDto
                {
                    CountryId = p.Country.CountryId,
                    CountryName = p.Country.CountryName,
                    CountryCode = p.Country.CountryCode,
                    PhoneCode = p.Country.PhoneCode
                },

                ProductStatusId = p.ProductStatusId,
                ProductStatus = p.ProductStatus == null ? null : new GetProductStatusDto
                {
                    ProductStatusId = p.ProductStatus.ProductStatusId,
                    StatusName = p.ProductStatus.StatusName,
                    Notes = p.ProductStatus.Notes
                },

                CategoryId = p.CategoryId,
                Category = p.Category == null ? null : new GetCategoryDto
                {
                    CategoryId = p.Category.CategoryId,
                    Name = p.Category.Name
                },

                WeightId = p.WeightId,
                Weight = p.Weight != null ? new GetWeightDto
                {
                    WeightId = p.Weight.WeightId,
                    WeightType = p.Weight.WeightType,
                    Net = p.Weight.Net,
                    Gross = p.Weight.Gross,
                    Unit = p.Weight.Unit,
                    Amount = p.Weight.Amount
                } : null,

                CatchWeightType = p.CatchWeightType,

                IsOrganicCertified = p.IsOrganicCertified,
                OrganicCertificationVerified = p.OrganicCertificationVerified,
                Conventional = p.Conventional,

                ImageUrl = p.ImageUrl,

                // Related entity IDs
                ProductDetailIds = p.ProductDetails.Select(d => d.ProductDetailId).ToList(),
                //DocumentIds = p.ProductDocuments.Select(d => d.DocumentId).ToList(),

                // Auditing from BaseEntity
                //Base Fields
                CreatedDate = p.CreatedDate,
                LastUpdatedOn = p.LastUpdatedOn,

                CreatedById = p.CreatedById,
                CreatedBy = p.CreatedBy == null ? null : new GetUserDto
                {
                    UserId = p.CreatedBy.UserId,
                    FirstName = p.CreatedBy.FirstName,
                    LastName = p.CreatedBy.LastName,
                    Email = p.CreatedBy.Email,
                    Title = p.CreatedBy.Title,
                    AvatarUrl = p.CreatedBy.AvatarUrl
                    //Add more as needed refer GetUserDto
                },

                UpdatedById = p.UpdatedById,
                UpdatedBy = p.UpdatedById == null ? null : new GetUserDto
                {
                    UserId = p.UpdatedBy.UserId,
                    FirstName = p.UpdatedBy.FirstName,
                    LastName = p.UpdatedBy.LastName,
                    Email = p.UpdatedBy.Email,
                    Title = p.UpdatedBy.Title,
                    AvatarUrl = p.UpdatedBy.AvatarUrl
                    //Add more as needed refer GetUserDto
                }
            };

            // 5) Delegate paging, sorting, projection to the helper
            return await query.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: projection
            );
        }

        // ,Dimension dimension,
        //Value value
        public async Task<int> AddProductWithRelatedEntitiesAsync(
            Product product
        )
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Step 1: Add Dimension
                //await _context.Dimensions.AddAsync(dimension);
                //await _context.SaveChangesAsync();
                //product.DimensionsId = dimension.DimensionId;

                // Step 2: Add Value
                //await _context.Values.AddAsync(value);
                //await _context.SaveChangesAsync();
                //product.ValueId = value.ValueId;

                // Step 3: Add Product
                //await _context.Products.AddAsync(product);
                //await _context.SaveChangesAsync();
                await AddAsync(product);

                // Commit transaction
                await transaction.CommitAsync();

                return product.ProductId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}

//p.Identification.ToLower().Contains(term) ||
//p.LotNumber.ToLower().Contains(term) ||
//p.ShippingName.ToLower().Contains(term) ||
//p.LineItemNumber.ToLower().Contains(term) ||
//p.Nmfc.ToLower().Contains(term) ||
//p.NmfcSub.ToLower().Contains(term) ||
//p.Ref.ToLower().Contains(term) ||
//p.HazardClass.ToLower().Contains(term) ||
//p.PackingGroup.ToLower().Contains(term) ||

//if (!string.IsNullOrWhiteSpace(parameters.Identification))
//    query = query.Where(p => p.Identification.Contains(parameters.Identification));

//if (!string.IsNullOrWhiteSpace(parameters.LotNumber))
//    query = query.Where(p => p.LotNumber.Contains(parameters.LotNumber));

//if (!string.IsNullOrWhiteSpace(parameters.ShippingName))
//    query = query.Where(p => p.ShippingName.Contains(parameters.ShippingName));

//if (!string.IsNullOrWhiteSpace(parameters.LineItemNumber))
//    query = query.Where(p => p.LineItemNumber.Contains(parameters.LineItemNumber));

//if (!string.IsNullOrWhiteSpace(parameters.Nmfc))
//    query = query.Where(p => p.Nmfc.Contains(parameters.Nmfc));

//if (!string.IsNullOrWhiteSpace(parameters.NmfcSub))
//    query = query.Where(p => p.NmfcSub.Contains(parameters.NmfcSub));

//if (!string.IsNullOrWhiteSpace(parameters.Ref))
//    query = query.Where(p => p.Ref.Contains(parameters.Ref));

//if (!string.IsNullOrWhiteSpace(parameters.HazardClass))
//    query = query.Where(p => p.HazardClass.Contains(parameters.HazardClass));

//if (parameters.HasExceptions.HasValue)
//    query = query.Where(p => p.HasExceptions == parameters.HasExceptions.Value);

//if (!string.IsNullOrWhiteSpace(parameters.PackingGroup))
//    query = query.Where(p => p.PackingGroup.Contains(parameters.PackingGroup));

//if (parameters.Price.HasValue)
//    query = query.Where(p => p.Price == parameters.Price.Value);

//if (parameters.TotalValue.HasValue)
//    query = query.Where(p => p.TotalValue == parameters.TotalValue.Value);

//Identification = p.Identification,
//LotNumber = p.LotNumber,
//ShippingName = p.ShippingName,
//LineItemNumber = p.LineItemNumber,
//Nmfc = p.Nmfc,
//NmfcSub = p.NmfcSub,
//Ref = p.Ref,
//HazardClass = p.HazardClass,
//HasExceptions = p.HasExceptions,
//PackingGroup = p.PackingGroup,

//QuantityId = p.QuantityId,
//Quantity = new GetQuantityDto
//{
//    QuantityId = p.Quantity.QuantityId,
//    Amount = p.Quantity.Amount,
//    Unit = p.Quantity.Unit
//},

//QtyUnitId = p.QtyUnitId,
//QtyUnit = new GetQtyUnitDto
//{
//    QtyUnitId = p.QtyUnit.QtyUnitId,
//    Key = p.QtyUnit.Key,
//    Value = p.QtyUnit.Value
//},

//HandlingQuantityId = p.HandlingQuantityId,
//HandlingQuantity = new GetQuantityDto
//{
//    QuantityId = p.HandlingQuantity.QuantityId,
//    Amount = p.HandlingQuantity.Amount,
//    Unit = p.HandlingQuantity.Unit
//},

//HandlingQtyUnitId = p.HandlingQtyUnitId,
//HandlingQtyUnit = new GetQtyUnitDto
//{
//    QtyUnitId = p.HandlingQtyUnit.QtyUnitId,
//    Key = p.HandlingQtyUnit.Key,
//    Value = p.HandlingQtyUnit.Value
//},

//ValueId = p.ValueId,
//Value = new GetValueDto
//{
//    ValueId = p.Value.ValueId,
//    Amount = p.Value.Amount,
//    CurrencyId = p.Value.CurrencyId
//},

//TemperatureId = p.TemperatureId,
//Temperature = p.TemperatureInstructions != null ? new GetTemperatureDto
//{
//    TemperatureId = p.TemperatureInstructions.TemperatureId,
//    TemperatureName = p.TemperatureInstructions.TemperatureName,
//    Temp = p.TemperatureInstructions.Temp,
//    Unit = p.TemperatureInstructions.Unit,
//    Max = p.TemperatureInstructions.Max,
//    Min = p.TemperatureInstructions.Min,
//    TemperatureStatusId = p.TemperatureInstructions.TemperatureStatusId
//} : null,

//FreightClassId = p.FreightClassId,
//FreightClass = p.FreightClass != null ? new GetFreightClassDto
//{
//    FreightClassId = p.FreightClass.FreightClassId,
//    Key = p.FreightClass.Key,
//    Value = p.FreightClass.Value
//} : null,

//VolumeId = p.VolumeId,
//Volume = p.Volume != null ? new GetVolumeDto
//{
//    VolumeId = p.Volume.VolumeId,
//    Value = p.Volume.Value,
//    UnitId = p.Volume.UnitId
//} : null,

//DimensionsId = p.DimensionsId,
//Dimensions = p.Dimensions != null ? new GetDimensionDto
//{
//    DimensionId = p.Dimensions.DimensionId,
//    Length = p.Dimensions.Length,
//    Width = p.Dimensions.Width,
//    Height = p.Dimensions.Height,
//    Unit = p.Dimensions.Unit
//} : null,

//CustomerId = p.CustomerId,
//Customer = p.Customer != null ? new GetCustomerDto
//{
//    CustomerId = p.Customer.CustomerId,
//    Name = p.Customer.Name,
//    TaxId = p.Customer.TaxId,
//    //CustomerPO = p.Customer.CustomerPO
//} : null,

//ContactInfoId = p.ContactInfoId,

//ContactInfo = p.ContactInfo == null ? null : new GetContactInfoDto
//{
//    ContactInfoId = p.ContactInfo.ContactInfoId,
//    Name = p.ContactInfo.Name,
//    Title = p.ContactInfo.Title,
//    NickName = p.ContactInfo.NickName,
//    DateOfBirth = p.ContactInfo.DateOfBirth,

//    Addresses = p.ContactInfo.Addresses.AsQueryable().Select(AddressSelector()).ToList(),
//    Emails = p.ContactInfo.Emails.AsQueryable().Select(EmailSelector()).ToList(),
//    Phones = p.ContactInfo.Phones.AsQueryable().Select(PhoneSelector()).ToList(),

//    AddressIds = p.ContactInfo.Addresses.Select(a => a.AddressId).ToList(),
//    EmailIds = p.ContactInfo.Emails.Select(e => e.EmailId).ToList(),
//    PhoneIds = p.ContactInfo.Phones.Select(p => p.PhoneId).ToList()
//},

//LocationId = p.LocationId,
//Location = p.Location != null ? new GetLocationDto
//{
//    LocationId = p.Location.LocationId,
//    ContactInfoId = p.Location.ContactInfoId,
//    Name = p.Location.Name,
//    LocationType = p.Location.LocationType,
//    Lon = p.Location.Lon,
//    Lat = p.Location.Lat
//} : null,

//ShelfLifeId = p.ShelfLifeId,
//ShelfLife = p.ShelfLife != null ? new GetShelfLifeDto
//{
//    ShelfLifeId = p.ShelfLife.ShelfLifeId,
//    Value = p.ShelfLife.Value,
//    ShelfLifeType = p.ShelfLife.ShelfLifeType
//} : null,

//TraceabilityId = p.TraceabilityId,
//Traceability = p.Traceability != null ? new GetTraceabilityDto
//{
//    TraceabilityId = p.Traceability.TraceabilityId,

//    BaseIdName = p.Traceability.BaseIdName,
//    AltBaseIdName = p.Traceability.AltBaseIdName,

//    SecondaryIdName = p.Traceability.SecondaryIdName,
//    AltSecondaryIdName = p.Traceability.AltSecondaryIdName,

//    TertiaryIdName = p.Traceability.TertiaryIdName,
//    AltTertiaryIdName = p.Traceability.AltTertiaryIdName
//} : null,

//SpecialConditionId = p.SpecialConditionId,
//SpecialCondition = p.SpecialCondition != null ? new GetSpecialConditionDto
//{
//    SpecialConditionId = p.SpecialCondition.SpecialConditionId,
//    IsHazmat = p.SpecialCondition.IsHazmat,
//    IsOdorSensitive = p.SpecialCondition.IsOdorSensitive,
//    IsPerishable = p.SpecialCondition.IsPerishable,
//} : null,

//Unit = p.Unit,
//HandlingUnit = p.HandlingUnit,
//Price = p.Price,
//TotalValue = p.TotalValue,
