using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Category;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Country;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Value;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.FreightClass;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Dimension;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.QtyUnit;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Quantity;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Volume;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Weight;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Package.Traceability;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.ProductStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.ShelfLife;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.SpecialCondition;
using ProducingAPI.Core.Domain.DTOs.Entities.Temperatures;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Products
{
    public class GetProductDto : BaseEntityDto
    {
        public int ProductId { get; set; }
        public string CustomId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }

        public int CountryId { get; set; }
        public GetCountryDto? Country { get; set; }

        // Foreign key references as IDs
        public int ProductStatusId { get; set; }
        public GetProductStatusDto? ProductStatus { get; set; }

        public int? CategoryId { get; set; }
        public GetCategoryDto? Category { get; set; }

        public int WeightId { get; set; }
        public GetWeightDto? Weight { get; set; }
        public string CatchWeightType { get; set; }

        public bool IsOrganicCertified { get; set; }
        public bool OrganicCertificationVerified { get; set; }
        public bool Conventional { get; set; }

        public string ImageUrl { get; set; }

        // Only keep ProductDetailIds as they are directly related to the Product entity
        public ICollection<int> ProductDetailIds { get; set; }
        //public ICollection<int> DocumentIds { get; set; }
    }
}
// Composite key relationships are handled elsewhere (do not include IDs for these)
// e.g., ProductAttribute, ProductNote, ProductPackage, ProductPickUpLocation, ProductDeliveryLocation
//public int? DocumentId { get; set; }

//public string Identification { get; set; }
//public string LotNumber { get; set; }
//public string ShippingName { get; set; }
//public string LineItemNumber { get; set; }
//public string Nmfc { get; set; }
//public string NmfcSub { get; set; }
//public string Ref { get; set; }
//public string HazardClass { get; set; }
//public bool HasExceptions { get; set; }
//public string PackingGroup { get; set; }

//public int QuantityId { get; set; }
//public GetQuantityDto Quantity { get; set; }

//public int QtyUnitId { get; set; }
//public GetQtyUnitDto QtyUnit { get; set; }

//public int HandlingQuantityId { get; set; }
//public GetQuantityDto HandlingQuantity { get; set; }

//public int HandlingQtyUnitId { get; set; }
//public GetQtyUnitDto HandlingQtyUnit { get; set; }

//public int ValueId { get; set; }
//public GetValueDto Value { get; set; }

//public int? TemperatureId { get; set; }
//public GetTemperatureDto Temperature { get; set; }

//public int? FreightClassId { get; set; }
//public GetFreightClassDto FreightClass { get; set; }

//public int? VolumeId { get; set; }
//public GetVolumeDto Volume { get; set; }

//public int? DimensionsId { get; set; }
//public GetDimensionDto Dimensions { get; set; }

//public int? CustomerId { get; set; }
//public GetCustomerDto Customer { get; set; }

//public int? ContactInfoId { get; set; }
//public GetContactInfoDto ContactInfo { get; set; }

//public int? LocationId { get; set; }
//public GetLocationDto Location { get; set; }

//public int? ShelfLifeId { get; set; }
//public GetShelfLifeDto ShelfLife { get; set; }

//public int? TraceabilityId { get; set; }
//public GetTraceabilityDto Traceability { get; set; }

//public int? SpecialConditionId { get; set; }
//public GetSpecialConditionDto SpecialCondition { get; set; }

//public string Unit { get; set; }
//public string HandlingUnit { get; set; }
//public decimal Price { get; set; }
//public decimal Currency { get; set; }
//public decimal TotalValue { get; set; }