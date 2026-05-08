using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Times;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class GlobalRoute
    {
        [Key]
        public int GlobalRouteId { get; set; }
        public int GlobalLocationId { get; set; }
        public string AppointmentNo { get; set; }
        public string Name { get; set; }
        public string SchedulingType { get; set; }
        public string StopType { get; set; }
        public string TimeZone { get; set; }
        public string Locode { get; set; }
        public string SegmentId { get; set; }
        public int SegmentSequence { get; set; }
        public int Sequence { get; set; }
        public string State { get; set; }

        public int AppointmentId { get; set; }
        [ForeignKey("AppointmentId")]
        public Appointment Appointment { get; set; }

        public int ShipmentAttributeId { get; set; }
        [ForeignKey("ShipmentAttributeId")]
        public ShipmentAttribute ShipmentAttribute { get; set; }

        public bool IsShipmentDwellTimeEdited { get; set; }

        public int ExpectedDwellTimeId { get; set; }
        [ForeignKey("ExpectedDwellTimeId")]
        public ExpectedDwellTime ExpectedDwellTime { get; set; }

        public int LayoverTimeId { get; set; }
        [ForeignKey("LayoverTimeId")]
        public LayoverTime LayoverTime { get; set; }

        public int PlannedDateId { get; set; }
        [ForeignKey("PlannedDateId")]
        public PlannedDate PlannedDate { get; set; }

        public int OriginalAppointmentDateId { get; set; }
        [ForeignKey("OriginalAppointmentDateId")]
        public OriginalAppointmentDate OriginalAppointmentDate { get; set; }

        public int PlannedAppointmentDateId { get; set; }
        [ForeignKey("PlannedAppointmentDateId")]
        public PlannedAppointmentDate PlannedAppointmentDate { get; set; }

        public int TransportationId { get; set; }
        [ForeignKey("TransportationId")]
        public Transportation Transportation { get; set; }

        public int FragmentDistanceId { get; set; }
        [ForeignKey("FragmentDistanceId")]
        public FragmentDistance FragmentDistance { get; set; }

        public int StopLevelFragmentDistanceId { get; set; }
        [ForeignKey("StopLevelFragmentDistanceId")]
        public StopLevelFragmentDistance StopLevelFragmentDistance { get; set; }

        public ICollection<Order> CustomerOrder { get; set; }
        public ICollection<Order> CarrierOrder { get; set; }
    }
}
