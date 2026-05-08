using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Products;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderProduct
{
    public class GetOrderProductDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }
        public GetProductDto? Product { get; set; }

        public string? UOM { get; set; }
        public double? Pallets { get; set; }

        public bool? RequiresOrganicCertification { get; set; }
        public bool? OrganicCertificationVerified { get; set; }
        public bool? Conventional { get; set; }

        public decimal OrderedQuantity { get; set; }
        public string QuantityUnit { get; set; }

        public string? Temperature { get; set; }
        public string? TemperatureType { get; set; }

        //public decimal Rebate { get; set; }

        public decimal Price { get; set; }
        public decimal Cost { get; set; }

        public int? ShipperVendorCustomerId { get; set; }
        public GetCustomerDto ShipperVendorCustomer { get; set; }

        public string? PickupNumber { get; set; }
        public string? Label { get; set; }

        public bool IsPaid { get; set; }
        public string? CheckNumber { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal? Discount { get; set; }
    }
}
