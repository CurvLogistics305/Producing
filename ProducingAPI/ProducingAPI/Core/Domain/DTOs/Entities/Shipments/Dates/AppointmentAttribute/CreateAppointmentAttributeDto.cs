namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentAttribute
{
    public class CreateAppointmentAttributeDto
    {
        public int EquipmentId { get; set; }  // Optional, depending on requirements
        public int CarrierId { get; set; }  // Required ID of related Carrier entity
        public int DirectionId { get; set; }  // Required ID of related Direction entity
        public string TypeInfo { get; set; }  // Optional or required, depending on your use case
        public string ServiceType { get; set; }  // Optional or required
        public string TrailerType { get; set; }  // Optional or required

        public ICollection<int> NoteIds { get; set; }  // Collection of related Note IDs
        public ICollection<int> AppointmentServiceIds { get; set; }  // Collection of related AppointmentService IDs
        public ICollection<string> UserIds { get; set; }  // Collection of related User IDs (string for User IDs)
        public ICollection<int> OrderIds { get; set; }  // Collection of related Order IDs
    }
}
