namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.PlannedDate
{
    public class CreatePlannedDateDto
    {
        public string SchedulingType { get; set; }
        public int AppointmentId { get; set; }
    }
}
