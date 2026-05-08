using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Carrier;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer;
using ProducingAPI.Core.Domain.DTOs.Entities.Locations.LocationInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Note;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderProduct;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Deliveries;
using ProducingAPI.Core.Domain.DTOs.Entities.Orders.OrderShare;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Origin;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.PickUps;
using ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Transportation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Orders
{
    public class GetOrderDto : BaseEntityDto
    {
        public int OrderId { get; set; }

        public int? LegacyPO { get; set; }

        public DateTime ShipDate { get; set; }

        public DateTime PlannedShipDate { get; set; }
        public DateTime ActualShipDate { get; set; }

        public DateTime PlannedDeliveryDate { get; set; }
        public DateTime ActualDeliveryDate { get; set; }

        public int? PONumber { get; set; }
        public string? CustomerPONumber { get; set; }
        public string? ShipperPONumber { get; set; }
        public string CustomId { get; set; }

        public int OrderStatusId { get; set; }
        public GetOrderStatusDto OrderStatus { get; set; }

        public string PaymentTerms { get; set; }

        public string Phase { get; set; }
        public int LineItemNumberCounter { get; set; }

        //Additional Customer Role participants
        public int BuyerCustomerId { get; set; }
        public GetCustomerDto BuyerCustomer { get; set; }

        public int? GrowerCustomerId { get; set; }
        public GetCustomerDto GrowerCustomer { get; set; }
        //Additional Customer Role participants

        public int? CustomerGlobalRouteId { get; set; }

        public int? CarrierId { get; set; }
        public GetCarrierDto? Carrier { get; set; }

        public int? TransportationId { get; set; }
        public GetTransportationDto? Transportation { get; set; }

        public int? CarrierGlobalRouteId { get; set; }

        public DateTime? InvoiceDate { get; set; }
        public DateTime? PaymentDate { get; set; }

        public bool IsReceived { get; set; }
        public string? ReceivedCheckNumber { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public decimal? ReceivedDiscount { get; set; }

        public bool CopyToCarrierOrder { get; set; }

        public int? OriginId { get; set; } //LocationInfoId
        public GetLocationInfoDto? Origin { get; set; }

        public int? DestinationId { get; set; } //LocationInfoId
        public GetLocationInfoDto? Destination { get; set; }

        public int ShipmentCount { get; set; }

        public int? PickUpId { get; set; }
        public GetPickUpDto PickUp { get; set; }

        public int? DeliveryId { get; set; }
        public GetDeliveryDto Delivery { get; set; }

        public int TotalMiles { get; set; }
        public decimal? TotalCost { get; set; }

        public ICollection<int> ProductIds { get; set; }

        public ICollection<GetOrderProductDto> OrderProducts { get; set; } = [];
        public ICollection<GetNoteDto> OrderNotes { get; set; } = [];
        public ICollection<GetOrderShareDto> OrderShares { get; set; } = [];

        public ICollection<int> CostIds { get; set; }
        public ICollection<int> RouteIds { get; set; }
        public ICollection<int> DocumentIds { get; set; }
        public ICollection<int> PaymentIds { get; set; }
        public ICollection<int> InvoiceIds { get; set; }
        public ICollection<int> DeductionIds { get; set; }
        public ICollection<int> EquipmentIds { get; set; }
        public ICollection<int> ShipmentIds { get; set; }
        public ICollection<int> FlexAttributeIds { get; set; }
        public ICollection<int> LtlShipmentServiceWrapperIds { get; set; }
    }
}

//TBD
//public ICollection<int> UserGroups { get; set; }

//public int ShipperVendorCustomerId { get; set; }
//public GetCustomerDto ShipperVendorCustomer { get; set; }

//public bool IsParentOrder { get; set; }
//public int? ParentOrderId { get; set; }
//public int OrderTypeId { get; set; }
//public int VendorId { get; set; }
//public int DirectionId { get; set; }
//public DateTime? StartDate { get; set; }
//public DateTime? EndDate { get; set; }
//public int LaneId { get; set; }