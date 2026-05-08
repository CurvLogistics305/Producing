namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.AppointmentAttribute
{
    public class GetAppointmentAttributeDto
    {
        public int AppointmentAttributeId { get; set; }
        public int EquipmentId { get; set; }
        public int CarrierId { get; set; }
        //public GetCarrierDto Carrier { get; set; }  // Injected Carrier DTO
        public int DirectionId { get; set; }
        //public GetDirectionDto Direction { get; set; }  // Injected Direction DTO
        public string TypeInfo { get; set; }
        public string ServiceType { get; set; }
        public string TrailerType { get; set; }

        public ICollection<int> NoteIds { get; set; }  // Injected collection of Note DTOs
        public ICollection<int> AppointmentServiceIds { get; set; }  // Injected collection of AppointmentService DTOs
        public ICollection<string> UserIds { get; set; }  // Injected collection of User DTOs
        public ICollection<int> OrderIds { get; set; }  // Injected collection of Order DTOs
    }
}
