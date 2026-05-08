using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Transportation;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders
{
    public class UpdateOrderDto
    {
        //AUTHOR
        public string UpdatedById { get; set; } // UserId for update

        public string CustomId { get; set; }

        public DateTime? ShipDate { get; set; }
        public DateTime? PlannedShipDate { get; set; }
        public DateTime? ActualShipDate { get; set; }

        public DateTime? PlannedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }

        public string? CustomerPONumber { get; set; }
        public string? ShipperPONumber { get; set; }

        public int? OrderStatusId { get; set; }
        public string PaymentTerms { get; set; }
        public string Phase { get; set; }

        //Additional Customer Role participants
        public int? BuyerCustomerId { get; set; }
        //public int? ShipperVendorCustomerId { get; set; }
        public int? GrowerCustomerId { get; set; }
        //Additional Customer Role participants

        public int? CustomerGlobalRouteId { get; set; }

        public int? CarrierId { get; set; }

        public int? TransportationId { get; set; }
        public UpdateTransportationDto Transportation { get; set; }


        public int? CarrierGlobalRouteId { get; set; }

        public DateTime? InvoiceDate { get; set; }
        public DateTime? PaymentDate { get; set; }

        public bool? IsReceived { get; set; }
        public string? ReceivedCheckNumber { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public decimal? ReceivedDiscount { get; set; }

        public bool? CopyToCarrierOrder { get; set; }

        public int? OriginId { get; set; }
        public int? DestinationId { get; set; }

        public int? PickUpId { get; set; }
        public int? DeliveryId { get; set; }

        public int? TotalMiles { get; set; }
    }
}

//public int? ParentOrderId { get; set; }
//public int? OrderTypeId { get; set; }
//public int? VendorId { get; set; }
//public int? DirectionId { get; set; }
//public DateTime? StartDate { get; set; }
//public DateTime? EndDate { get; set; }
//public int? LaneId { get; set; }