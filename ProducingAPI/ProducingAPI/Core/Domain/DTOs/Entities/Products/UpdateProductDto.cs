using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Products
{
    public class UpdateProductDto : BaseEntityDto
    {
        public string CustomId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }
        public int CountryId { get; set; }

        public int ProductStatusId { get; set; }
        public int? CategoryId { get; set; }

        public int? WeightId { get; set; }

        public string CatchWeightType { get; set; }

        public bool IsOrganicCertified { get; set; }
        public bool OrganicCertificationVerified { get; set; }
        public bool Conventional { get; set; }
        public string ImageUrl { get; set; }

        // Only include ProductDetailIds if necessary for updates
        public ICollection<int> ProductDetailIds { get; set; }

        //public ICollection<int> DocumentIds { get; set; }
        //public int? DocumentId { get; set; }
    }
}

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
//public int QtyUnitId { get; set; }
//public int HandlingQuantityId { get; set; }
//public int HandlingQtyUnitId { get; set; }
//public int ValueId { get; set; }
//public int? TemperatureId { get; set; }
//public int? FreightClassId { get; set; }
//public int? VolumeId { get; set; }
//public int? DimensionsId { get; set; }

//public int? CustomerId { get; set; }
//public int? ContactInfoId { get; set; }
//public int? LocationId { get; set; }
//public int? ShelfLifeId { get; set; }
//public int? TraceabilityId { get; set; }
//public int? SpecialConditionId { get; set; }

//public string Unit { get; set; }
//public string HandlingUnit { get; set; }
//public decimal Price { get; set; }
//public decimal Currency { get; set; }
//public decimal TotalValue { get; set; }
