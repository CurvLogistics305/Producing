namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes
{
    public class GetRouteDto
    {
        public int RouteId { get; set; }
        public int GlobalLocationId { get; set; }
        public string StopType { get; set; }
        public int AddressId { get; set; }
        public int Sequence { get; set; }
        public string State { get; set; }
        public string AppointmentNo { get; set; }
        public int AppointmentId { get; set; }
        public int OriginalAppointmentId { get; set; }
        public int ShipmentAttributeId { get; set; }
    }
}
