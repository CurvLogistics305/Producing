namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentAttribute
{
    public class UpdateAppointmentAttributeDto
    {
        public int AppointmentAttributeId { get; set; }  // Required for identifying the attribute to update

        public int EquipmentId { get; set; }  // Optional or required, depending on your logic
        public int CarrierId { get; set; }  // Required, assuming Carrier is always tied to the attribute
        public int DirectionId { get; set; }  // Required
        public string TypeInfo { get; set; }  // Optional or required
        public string ServiceType { get; set; }  // Optional or required
        public string TrailerType { get; set; }  // Optional or required

        public ICollection<int> NoteIds { get; set; }  // Optional, to update related Notes
        public ICollection<int> AppointmentServiceIds { get; set; }  // Optional, to update related AppointmentServices
        public ICollection<string> UserIds { get; set; }  // Optional, to update related Users
        public ICollection<int> OrderIds { get; set; }  // Optional, to update related Orders
    }
}
