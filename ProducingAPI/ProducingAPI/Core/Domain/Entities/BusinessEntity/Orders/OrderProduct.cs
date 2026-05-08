//using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

//NOTE: Shto conventional gjithka
namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders
{
    public class OrderProduct// : BaseEntity
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        public string UOM { get; set; }

        public double? Pallets { get; set; }

        // Certification fields
        public bool? RequiresOrganicCertification { get; set; }
        public bool? OrganicCertificationVerified { get; set; }
        public bool? Conventional { get; set; }

        // Quantity fields
        public decimal OrderedQuantity { get; set; }
        public string QuantityUnit { get; set; }

        public string? Temperature { get; set; }
        public string? TemperatureType { get; set; }

        //Financials
        //public decimal Rebate { get; set; } //Price of Selling
        public decimal Price { get; set; } //Price of Selling -> will be billed to customer
        public decimal Cost { get; set; } //Price of Buying 

        [Required]
        public int? ShipperVendorCustomerId { get; set; }
        [ForeignKey("ShipperVendorCustomerId")]
        public Customer? ShipperVendorCustomer { get; set; }

        public string? PickupNumber { get; set; }   // shows in "Pickup#" column
        public string? Label { get; set; }

        // Payables payment tracking
        public bool IsPaid { get; set; } = false;
        public string? CheckNumber { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal? Discount { get; set; }
        public decimal? AmountPaid { get; set; }

        public ICollection<Payment> Payments { get; set; } = [];
    }
}

// Handling quantity (optional)
//public decimal? HandlingQuantity { get; set; }
//public string HandlingUnit { get; set; }
