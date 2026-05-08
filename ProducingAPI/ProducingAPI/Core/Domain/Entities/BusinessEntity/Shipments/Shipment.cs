using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;
using ProducingAPI.Core.Domain.Entities.Global.Groups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class Shipment
    {
        [Key]
        public int ShipmentId { get; set; }

        public string CustomId { get; set; }

        public string Type { get; set; }

        public int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        [Required]
        public int ShipmentStatusId { get; set; }

        [ForeignKey("ShipmentStatusId")]
        public ShipmentStatus ShipmentStatus { get; set; }

        public int ShipmentStartDateId { get; set; }

        [ForeignKey("ShipmentStartDateId")]
        public ShipmentStartDate StartDate { get; set; }

        public int ShipmentEndDateId { get; set; }

        [ForeignKey("ShipmentEndDateId")]
        public ShipmentStartDate EndDate { get; set; }

        public bool LtlShipment { get; set; }
        public string Phase { get; set; }

        [Required]
        public string Details { get; set; } // Information regarding the shipment

        public int MarginId { get; set; }
        [ForeignKey("MarginId")]
        public Margin Margin { get; set; }

        [Required]
        public string Origin { get; set; }

        [Required]
        public string Destination { get; set; }

        public int TransportationId { get; set; }

        [ForeignKey("TransportationId")]
        public Transportation Transportation { get; set; }

        public int TrackingId { get; set; }

        [ForeignKey("TrackingId")]
        public Tracking Tracking { get; set; }

        public int LaneId { get; set; }

        [ForeignKey("LaneId")]
        public Lane Lane { get; set; }

        public ICollection<GlobalRoute> GlobalRoutes { get; set; }
        public ICollection<ModeInfo> ModeInfos { get; set; }
        public ICollection<Group> Groups { get; set; }
        public ICollection<Equipment> Equipments { get; set; }
        public ICollection<Contributor> Contributors { get; set; }

        public ICollection<OrderShipment> OrderShipments { get; set; }
    }
}

//public ICollection<Order> CustomerOrders { get; set; }
//public ICollection<Order> CarrierOrders { get; set; }
//public ICollection<Order> Orders { get; set; }