namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments
{
    public class GetShipmentDto
    {
        public int ShipmentId { get; set; }
        public string CustomId { get; set; }
        public string Type { get; set; }

        public int OrderId { get; set; }

        public int ShipmentStatusId { get; set; }

        public int ShipmentStartDateId { get; set; }

        public int ShipmentEndDateId { get; set; }

        public bool LtlShipment { get; set; }
        public string Phase { get; set; }

        public int MarginId { get; set; }

        public string Details { get; set; } // Information regarding the shipment

        public string Origin { get; set; }
        public string Destination { get; set; }

        public int TransportationId { get; set; }

        public int TrackingId { get; set; }

        public int LaneId { get; set; }

        public ICollection<int> GlobalRouteIds { get; set; } // Collection of GlobalRoutes
        public ICollection<int> ModeInfoIds { get; set; } // Collection of ModeInfos
        public ICollection<int> GroupIds { get; set; } // Collection of Groups
        public ICollection<int> EquipmentIds { get; set; } // Collection of Equipments
        public ICollection<int> ContributorIds { get; set; } // Collection of Contributors
    }
}
