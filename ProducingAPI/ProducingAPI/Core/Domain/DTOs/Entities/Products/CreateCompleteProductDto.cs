using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Value;
using ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Dimension;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Products
{
    public class CreateCompleteProductDto
    {
        // 🌟 Product Core Details
        public string CustomId { get; set; } // User can manually enter or auto-generate
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }

        public string ImageUrl { get; set; }

        // 🌍 Classification & Status
        public int? CategoryId { get; set; }
        public int ProductStatusId { get; set; }
        public int CountryId { get; set; }

        public int WeightId { get; set; }
        public string CatchWeightType { get; set; }

        public bool IsOrganicCertified { get; set; }
        public bool OrganicCertificationVerified { get; set; }
        public bool Conventional { get; set; }

        public string CreatedById { get; set; }

        //public List<int> DocumentIds { get; set; } = [];
    }
}
// 📦 Shipping & Identification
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

// 🛠️ Handling & Quantities (Optional for Later)
//public int? QuantityId { get; set; }
//public int? QtyUnitId { get; set; }
//public int? HandlingQuantityId { get; set; }
//public int? HandlingQtyUnitId { get; set; }
//public string Unit { get; set; }
//public string HandlingUnit { get; set; }

// 💰 Pricing & Currency
//public decimal Price { get; set; }
//public int? CurrencyId { get; set; } //  FK to `Currency` -> related to Value -> contains Currency
//public CreateValueDto Value { get; set; }
//public int ValueId { get; set; } // FK to `Value`
//public decimal TotalValue { get; set; } // 🌟 Input-based (not auto-calculated)

// 🏭 Storage Conditions (Optional)
//public int? TemperatureId { get; set; }
//public int? FreightClassId { get; set; }
//public int? VolumeId { get; set; }
//public int? DimensionsId { get; set; }
//public CreateDimensionDto Dimensions { get; set; }

// 👥 Customer & Contact (Optional)
//public int? CustomerId { get; set; }
//public int ContactInfoId { get; set; }
//public CreateContactInfoDto ContactInfo { get; set; }

// ⏳ Shelf Life & Special Conditions (Optional)
//public int? LocationId { get; set; }
//public int? ShelfLifeId { get; set; }
//public int? TraceabilityId { get; set; }
//public int? SpecialConditionId { get; set; }