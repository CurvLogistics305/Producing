namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.PlannedDate
{
    public class GetPlannedDateDto
    {
        public int PlannedDateId { get; set; }
        public string SchedulingType { get; set; }
        public int AppointmentId { get; set; }
        //public GetAppointmentDto Appointment { get; set; }  // Injected Appointment DTO
    }
}
