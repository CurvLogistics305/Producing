using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.Flexes;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//using Route = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes.Route;
using LtlSSW = ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.LtlShipmentServiceWrapper.LtlShipmentServiceWrapper;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders
{
    public class Order : BaseEntity
    {
        [Key]
        public int OrderId { get; set; }

        public int? LegacyPO { get; set; } //Mirrors old system

        public int? PONumber { get; set; } //Currently attached to counter, suspect to be modified

        public DateTime ShipDate { get; set; }

        public DateTime PlannedShipDate { get; set; }
        public DateTime ActualShipDate { get; set; }

        public DateTime PlannedDeliveryDate { get; set; }
        public DateTime ActualDeliveryDate { get; set; }

        public string? CustomerPONumber { get; set; }
        public string? ShipperPONumber { get; set; }

        public string CustomId { get; set; }

        [Required]
        public int OrderStatusId { get; set; }

        [ForeignKey("OrderStatusId")]
        public OrderStatus OrderStatus { get; set; }

        public string PaymentTerms { get; set; }

        public string Phase { get; set; }
        public int LineItemNumberCounter { get; set; }

        [Required]
        public int BuyerCustomerId { get; set; }
        [ForeignKey("BuyerCustomerId")]
        public Customer BuyerCustomer { get; set; }

        //Flag to help with balance deduction/restoration logic
        public bool? BalanceDeducted { get; set; }

        public int? GrowerCustomerId { get; set; }
        //[ForeignKey("GrowerCustomerId")]
        public Customer GrowerCustomer { get; set; }

        public int? CustomerGlobalRouteId { get; set; }

        [ForeignKey("CustomerGlobalRouteId")]
        public GlobalRoute CustomerGlobalRoute { get; set; }

        public int? CarrierId { get; set; }

        [ForeignKey("CarrierId")]
        public Carrier? Carrier { get; set; }

        public int? TransportationId { get; set; }

        [ForeignKey("TransportationId")]
        public Transportation Transportation { get; set; }

        public int? CarrierGlobalRouteId { get; set; }

        [ForeignKey("CarrierGlobalRouteId")]
        public GlobalRoute CarrierGlobalRoute { get; set; }

        public DateTime? InvoiceDate { get; set; }
        public DateTime? PaymentDate { get; set; }

        // Receivables payment tracking
        public bool IsReceived { get; set; } = false;
        public string? ReceivedCheckNumber { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public decimal? ReceivedDiscount { get; set; }
        public decimal? AmountReceived { get; set; }

        public bool CopyToCarrierOrder { get; set; }

        public int? OriginId { get; set; }
        [ForeignKey("OriginId")]
        public LocationInfo Origin { get; set; }

        public int? DestinationId { get; set; }
        [ForeignKey("DestinationId")]
        public LocationInfo Destination { get; set; }

        //Unsure, suspect to be removed
        public int ShipmentCount { get; set; }

        public int? PickUpId { get; set; }

        [ForeignKey("PickUpId")]
        public PickUp PickUp { get; set; }

        public int? DeliveryId { get; set; }

        [ForeignKey("DeliveryId")]
        public Delivery Delivery { get; set; }

        public int TotalMiles { get; set; }

        public decimal? TotalCost { get; set; }

        //[ForeignKey("LaneId")]
        //public Lane Lane { get; set; }

        public ICollection<Note> Notes { get; set; } = [];
        public ICollection<OrderShare> OrderShares { get; set; } = [];
        public ICollection<OrderProduct> OrderProducts { get; set; }
        public ICollection<OrderCost> OrderCosts { get; set; }
        public ICollection<OrderRoute> OrderRoutes { get; set; }
        public ICollection<OrderDocument> OrderDocuments { get; set; }
        public ICollection<Payment> Payments { get; set; }
        public ICollection<Invoice> Invoices { get; set; }
        public ICollection<Deduction> Deductions { get; set; }
        public ICollection<Equipment> Equipments { get; set; }
        public ICollection<OrderShipment> OrderShipments { get; set; }
        public ICollection<FlexAttribute> FlexAttributes { get; set; }
        public ICollection<LtlSSW> LtlShipmentServiceWrappers { get; set; }
    }
}

//NOTE: nuk po dihet - TBD
//public ICollection<UserGroup> UserGroups { get; set; }

//public string? PickUpNumber { get; set; }

//[Required]
//public int CustomerId { get; set; }

//[ForeignKey("CustomerId")]
//public Customer Customer { get; set; }

//[Required]
//public int ShipperVendorCustomerId { get; set; }
//[ForeignKey("ShipperVendorCustomerId")]
//public Customer ShipperVendorCustomer { get; set; }

//public int? VendorCustomerId { get; set; }
//[ForeignKey("VendorCustomerId")]
//public Customer VendorCustomer { get; set; }

// Additional Customer Participants

//public DateTime? StartDate { get; set; }

//public DateTime? EndDate { get; set; }

//[Required]
//public int ShipmentId { get; set; }

//[ForeignKey("ShipmentId")]
//public Shipment Shipment { get; set; }

//public int LaneId { get; set; }

//public bool IsParentOrder { get; set; } = false;
////If Order is Split -> ParentOrder groups
//public int? ParentOrderId { get; set; }
//[ForeignKey("ParentOrderId")]
//public Order ParentOrder { get; set; }

//[Required]
//public int OrderTypeId { get; set; }

//[ForeignKey("OrderTypeId")]
//public OrderType OrderType { get; set; }

// Foreign key for the CustomerShipment relationship
//public int? CustomerShipmentId { get; set; }

//[ForeignKey("CustomerShipmentId")]
//public Shipment CustomerShipment { get; set; }

// Foreign key for the CarrierShipment relationship
//public int? CarrierShipmentId { get; set; }

//[ForeignKey("CarrierShipmentId")]
//public Shipment CarrierShipment { get; set; }

//[Required]
//public int VendorId { get; set; }

//[ForeignKey("VendorId")]
//public Vendor Vendor { get; set; }

//[Required]
//public int DirectionId { get; set; }
//[ForeignKey("DirectionId")]
//public Direction Direction { get; set; }


//NOTE: Switched to OrderProduct
//public ICollection<Product> Products { get; set; }
//public ICollection<Route> Routes { get; set; }
//public ICollection<Driver> Drivers { get; set; }

//public ICollection<Cost> Costs { get; set; }

//NOTE: Switched to OrderShipment
//public ICollection<Shipment> Shipments { get; set; }

//public ICollection<FlexAttribute> OriginFlexAttributes { get; set; }
//public ICollection<FlexAttribute> DestinationFlexAttributes { get; set; }