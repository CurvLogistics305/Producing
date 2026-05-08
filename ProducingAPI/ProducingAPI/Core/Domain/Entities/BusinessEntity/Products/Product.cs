using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;
using ProducingAPI.Core.Domain.Entities.Products;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products
{
    public class Product : BaseEntity
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        public string CustomId { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }
        public string? Note { get; set; }

        [Required]
        public int ProductStatusId { get; set; }

        [ForeignKey("ProductStatusId")]
        public ProductStatus ProductStatus { get; set; }

        public int? CategoryId { get; set; }

        //[ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        public int CountryId { get; set; }
        [ForeignKey("CountryId")]
        public Country Country { get; set; } //Country of Origin/Produce

        [Required]
        public int WeightId { get; set; }

        [ForeignKey("WeightId")]
        public Weight Weight { get; set; }

        public string CatchWeightType { get; set; }

        public bool IsOrganicCertified { get; set; }
        public bool OrganicCertificationVerified { get; set; }
        public bool Conventional { get; set; }

        public string? ImageUrl { get; set; }

        public ICollection<OrderProduct> OrderProducts { get; set; }

        public ICollection<ProductAttribute> ProductAttributes { get; set; }

        public ICollection<ProductNote> ProductNotes { get; set; }

        public ICollection<ProductPackage> ProductPackages { get; set; }
        //public ICollection<ProductDocument> ProductDocuments { get; set; }

        public ICollection<ProductPickUpLocation> ProductPickUpLocations { get; set; }
        public ICollection<ProductDeliveryLocation> ProductDeliveryLocations { get; set; }
        public ICollection<ProductDetail> ProductDetails { get; set; }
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

//[Required]
//public int QuantityId { get; set; }

//[ForeignKey("QuantityId")]
//public Quantity Quantity { get; set; }

//[Required]
//public int QtyUnitId { get; set; }

//[ForeignKey("QtyUnitId")]
//public QtyUnit QtyUnit { get; set; }

//[Required]
//public int HandlingQuantityId { get; set; }

//[ForeignKey("HandlingQuantityId")]
//public Quantity HandlingQuantity { get; set; }

//[Required]
//public int HandlingQtyUnitId { get; set; }

//[ForeignKey("HandlingQtyUnitId")]
//public QtyUnit HandlingQtyUnit { get; set; }

////NOTE: Ose heki, ose nfront end shtoj 2 inputa
//public string Unit { get; set; }
//public string HandlingUnit { get; set; }

//[Required]
//public decimal Price { get; set; }

//public decimal Currency { get; set; }

//public decimal Value { get; set; }
//public decimal TotalValue { get; set; }

//public int ValueId { get; set; }
//[ForeignKey("ValueId")]
//public Value Value { get; set; }

//public int? TemperatureId { get; set; }

//[ForeignKey("TemperatureId")]
//public Temperature TemperatureInstructions { get; set; }

//public int? FreightClassId { get; set; }

//[ForeignKey("FreightClassId")]
//public FreightClass FreightClass { get; set; }

//public int? VolumeId { get; set; }

//[ForeignKey("VolumeId")]
//public Volume Volume { get; set; }

//public int? DimensionsId { get; set; }

//[ForeignKey("DimensionsId")]
//public Dimension Dimensions { get; set; }

//public int? CustomerId { get; set; }
//[ForeignKey("CustomerId")]
//public Customer Customer { get; set; }

//public int? ContactInfoId { get; set; }

//[ForeignKey("ContactInfoId")]
//public ContactInfo ContactInfo { get; set; } //NOTE: Emergency? Or change to just contact?

//public int? LocationId { get; set; }

//[ForeignKey("LocationId")]
//public Location Location { get; set; }

//public int? ShelfLifeId { get; set; }

//[ForeignKey("ShelfLifeId")]
//public ShelfLife ShelfLife { get; set; }

//public int? TraceabilityId { get; set; }

//[ForeignKey("TraceabilityId")]
//public Traceability Traceability { get; set; }

//public int? SpecialConditionId { get; set; }

//[ForeignKey("SpecialConditionId")]
//public SpecialCondition SpecialCondition { get; set; }

//public int? DocumentId { get; set; }
//[ForeignKey("DocumentId")]
//public Document Document { get; set; }