namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.PlannedAppointmentDate
{
    public class CreatePlannedAppointmentDateDto
    {
        public string SchedulingType { get; set; }
        public int AppointmentRangeId { get; set; }
    }
}
