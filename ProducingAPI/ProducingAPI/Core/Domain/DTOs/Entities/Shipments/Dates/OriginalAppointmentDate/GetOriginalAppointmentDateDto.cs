namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.OriginalAppointmentDate
{
    public class GetOriginalAppointmentDateDto
    {
        public int OriginalAppointmentDateId { get; set; }
        public string SchedulingType { get; set; }
        public int AppointmentId { get; set; }
        //public GetAppointmentDto Appointment { get; set; }  // Injected Appointment DTO
    }
}
