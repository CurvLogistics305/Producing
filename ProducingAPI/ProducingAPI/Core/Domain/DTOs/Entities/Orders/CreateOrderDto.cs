namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders
{
    public class CreateOrderDto
    {
        public int? LegacyPO { get; set; }

        public DateTime ShipDate { get; set; }

        public DateTime PlannedShipDate { get; set; }
        //public DateTime ActualShipDate { get; set; }

        public DateTime PlannedDeliveryDate { get; set; }
        //public DateTime ActualDeliveryDate { get; set; }

        public string? CustomerPONumber { get; set; }
        public string? ShipperPONumber { get; set; }
        //public int? PONumber { get; set; }
        public int OrderStatusId { get; set; }
        public string PaymentTerms { get; set; }
        public string Phase { get; set; }
        public int LineItemNumberCounter { get; set; }

        public string CreatedById { get; set; } // UserId for creation

        //Additional Customer Role participants
        public int BuyerCustomerId { get; set; }
        //public int ShipperVendorCustomerId { get; set; }
        public int? GrowerCustomerId { get; set; }
        //Additional Customer Role participants

        public int? CustomerGlobalRouteId { get; set; }

        public int? CarrierId { get; set; }
        public int? CarrierGlobalRouteId { get; set; }

        public DateTime? InvoiceDate { get; set; }
        public DateTime? PaymentDate { get; set; }

        public bool CopyToCarrierOrder { get; set; }

        public int? OriginId { get; set; } // LocationInfoId
        public int? DestinationId { get; set; } // LocationInfoId

        public int ShipmentCount { get; set; }

        public int? PickUpId { get; set; }
        public int? DeliveryId { get; set; }

        public int TotalMiles { get; set; }

        public ICollection<int> ProductIds { get; set; }
        public ICollection<int> CostIds { get; set; }
        public ICollection<int> RouteIds { get; set; }
        public ICollection<int> DocumentIds { get; set; }
    }
}

//public string CustomId { get; set; }
//public bool IsParentOrder { get; set; } = false; // Allow setting as parent
//public int? ParentOrderId { get; set; }
//public int OrderTypeId { get; set; }
//public int VendorId { get; set; }
//public int DirectionId { get; set; }
//public DateTime? StartDate { get; set; }
//public DateTime? EndDate { get; set; }
//public int LaneId { get; set; }