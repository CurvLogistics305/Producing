using ProducingAPI.Core.Domain.DTOs.Entities.Customer;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderProduct
{
    public class CreateOrderProductDto
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }

        public string? UOM { get; set; }
        public double? Pallets { get; set; }

        public bool? RequiresOrganicCertification { get; set; }
        public bool? OrganicCertificationVerified { get; set; }
        public bool? Conventional { get; set; }

        public decimal OrderedQuantity { get; set; }
        public string QuantityUnit { get; set; }

        public string? Temperature { get; set; }
        public string? TemperatureType { get; set; }

        //public decimal Rebate { get; set; } // Selling Price

        public decimal Price { get; set; } // Selling Price
        public decimal Cost { get; set; }   // Buying Price

        public int ShipperVendorCustomerId { get; set; }
        //public GetCustomerDto ShipperVendorCustomer { get; set; }

        public string? PickupNumber { get; set; }
        public string? Label { get; set; }
    }
}
