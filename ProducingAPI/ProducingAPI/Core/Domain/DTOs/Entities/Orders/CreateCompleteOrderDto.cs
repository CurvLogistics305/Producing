using ProducingAPI.Core.Domain.DTOs.Entities.Note;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.FlexAttribute;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.LtlShipmentServiceWrapper;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderCost;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderDocument;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderProduct;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderRoute;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShipment;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Deduction;
using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Invoice;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Transportation;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders
{
    public class CreateCompleteOrderDto
    {
        public int? LegacyPO { get; set; }

        public DateTime ShipDate { get; set; }

        public DateTime PlannedShipDate { get; set; }
        //public DateTime ActualShipDate { get; set; }

        public DateTime PlannedDeliveryDate { get; set; }
        //public DateTime ActualDeliveryDate { get; set; }

        public string? CustomerPONumber { get; set; }
        public string? ShipperPONumber { get; set; }
        // Basic Order Info
        //public int? PONumber { get; set; }
        public int OrderStatusId { get; set; }

        public string PaymentTerms { get; set; }

        public string Phase { get; set; }
        public int LineItemNumberCounter { get; set; }

        public string CreatedById { get; set; }

        // Customer & Carrier

        //Additional Customer Role participants
        public int BuyerCustomerId { get; set; }
        //public int ShipperVendorCustomerId { get; set; }
        public int? GrowerCustomerId { get; set; }
        //Additional Customer Role participants

        public int? CustomerGlobalRouteId { get; set; }

        public int? CarrierId { get; set; }

        public CreateTransportationDto? Transportation { get; set; }

        public int? CarrierGlobalRouteId { get; set; }

        // Timing
        public DateTime? InvoiceDate { get; set; }
        public DateTime? PaymentDate { get; set; }

        // Locations
        public int? OriginId { get; set; }
        public int? DestinationId { get; set; }

        // Pickup & Delivery
        public int? PickUpId { get; set; }
        public int? DeliveryId { get; set; }

        // Optional Meta
        public bool CopyToCarrierOrder { get; set; }
        public int ShipmentCount { get; set; }
        public int TotalMiles { get; set; }

        // Collections (Associated)
        public List<CreateOrderProductDto> OrderProducts { get; set; } = [];
        public List<CreateOrderDocumentDto> OrderDocuments { get; set; } = [];
        public List<CreateOrderCostDto> OrderCosts { get; set; } = [];
        public List<CreateOrderRouteDto> OrderRoutes { get; set; } = [];
        public List<int> DocumentIds { get; set; } = [];
        public List<int> EquipmentIds { get; set; } = [];
        public List<CreateOrderShipmentDto> OrderShipments { get; set; } = [];
        public List<CreateFlexAttributeDto> FlexAttributes { get; set; } = [];

        // Optional for later: may be out-of-scope for initial creation
        public List<CreatePaymentDto> Payments { get; set; } = [];
        public List<CreateInvoiceDto> Invoices { get; set; } = [];
        public List<CreateDeductionDto> Deductions { get; set; } = [];
        public List<CreateLtlShipmentServiceWrapperDto> LtlShipmentServiceWrappers { get; set; } = [];
        public List<CreateNoteDto> Notes { get; set; } = [];
    }
}

//public int LaneId { get; set; }

//public bool IsParentOrder { get; set; }
//public int? ParentOrderId { get; set; }

//public int OrderTypeId { get; set; }

// Vendor & Direction
//public int VendorId { get; set; }
//public int DirectionId { get; set; }

//public DateTime? StartDate { get; set; }
//public DateTime? EndDate { get; set; }
