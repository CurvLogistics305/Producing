namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.GlobalRoute
{
    public class GetGlobalRouteDto
    {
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
        public int ShipmentAttributeId { get; set; }
        public int ExpectedDwellTimeId { get; set; }
        public int LayoverTimeId { get; set; }
        public int PlannedDateId { get; set; }
        public int OriginalAppointmentDateId { get; set; }
        public int PlannedAppointmentDateId { get; set; }
        public int TransportationId { get; set; }
        public int FragmentDistanceId { get; set; }
        public int StopLevelFragmentDistanceId { get; set; }
        public ICollection<int> CustomerOrders { get; set; }
        public ICollection<int> CarrierOrders { get; set; }
    }
}
