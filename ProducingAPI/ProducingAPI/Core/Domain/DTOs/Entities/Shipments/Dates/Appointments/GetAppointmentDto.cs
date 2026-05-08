namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.Appointments
{
    public class GetAppointmentDto
    {
        public int AppointmentId { get; set; }
        public string ConfirmationNumber { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string TimeZone { get; set; }
        public bool HasTime { get; set; }
        //public int? AppointmentAttributeId { get; set; }
        //public GetAppointmentAttributeDto AppointmentAttribute { get; set; }  // Injected AppointmentAttribute DTO
    }
}
