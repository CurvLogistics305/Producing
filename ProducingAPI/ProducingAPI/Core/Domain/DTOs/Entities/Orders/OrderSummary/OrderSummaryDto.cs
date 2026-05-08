namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderSummary
{
    public class OrderSummaryDto
    {
        public int? LegacyPO { get; set; }

        public int OrderId { get; set; }
        public DateTime? ShipDate { get; set; }

        /// <summary>
        /// NOTE: New added fields per Order -> Update Navigator for detailed view
        /// </summary>
        public DateTime? PlannedShipDate { get; set; }
        public DateTime? ActualShipDate { get; set; }

        public DateTime? PlannedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        /// <summary>
        /// PER TARDHMEN
        /// </summary>

        public int? PONumber { get; set; }
        public string? CustomerPONumber { get; set; }
        public string? ShipperPONumber { get; set; }
        public string CustomId { get; set; }

        // Status & phase
        public string OrderStatusName { get; set; }
        public string Phase { get; set; }

        // Participants
        public string BuyerName { get; set; }
        public string ShipperVendorName { get; set; }
        public string GrowerName { get; set; }

        // Carrier
        public string CarrierName { get; set; }

        // Locations
        public string OriginName { get; set; }
        public string OriginCity { get; set; }
        public string DestinationName { get; set; }
        public string DestinationCity { get; set; }

        // Derived UX helpers
        public string RouteDisplay { get; set; }

        // Pickup / Delivery
        public DateTime? PickupPlannedDateTime { get; set; }
        public DateTime? DeliveryPlannedDateTime { get; set; }
        public string PickupStatus { get; set; }
        public string DeliveryStatus { get; set; }

        // Products
        public int ProductCount { get; set; }
        public List<OrderProductSummaryDto> Products { get; set; }

        // Optional derived helpers
        public decimal TotalPrice { get; set; }
        public decimal TotalCost { get; set; }
        public string ProductsLabel { get; set; }

        // Invoice & payment
        public DateTime? InvoiceDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public bool HasInvoice { get; set; }
        public bool HasPayment { get; set; }
    }

    public class OrderProductSummaryDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }

        public decimal OrderedQuantity { get; set; }
        public string QuantityUnit { get; set; }

        public decimal Price { get; set; }
        public decimal Cost { get; set; }

        public string? ShipperVendorName { get; set; }
        public string? PickupNumber { get; set; }
        public string? Label { get; set; }
    }
}
