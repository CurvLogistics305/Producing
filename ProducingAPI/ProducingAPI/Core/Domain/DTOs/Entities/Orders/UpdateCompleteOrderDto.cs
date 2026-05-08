using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderProduct;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Transportation;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders
{
    public class UpdateCompleteOrderDto
    {
        public string UpdatedById { get; set; }

        public DateTime? ShipDate { get; set; }

        public DateTime? PlannedShipDate { get; set; }
        public DateTime? ActualShipDate { get; set; }

        public DateTime? PlannedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }

        public string? CustomerPONumber { get; set; }
        public string? ShipperPONumber { get; set; }

        public string? PaymentTerms { get; set; }
        public string? Phase { get; set; }

        public int BuyerCustomerId { get; set; }
        public int? GrowerCustomerId { get; set; }

        public int? CarrierId { get; set; }

        public CreateTransportationDto? Transportation { get; set; }

        public int? OriginId { get; set; }
        public int? DestinationId { get; set; }

        public int? PickUpId { get; set; }
        public int? DeliveryId { get; set; }

        public int? TotalMiles { get; set; }

        public List<CreateOrderProductDto> OrderProducts { get; set; } = [];
    }
}
