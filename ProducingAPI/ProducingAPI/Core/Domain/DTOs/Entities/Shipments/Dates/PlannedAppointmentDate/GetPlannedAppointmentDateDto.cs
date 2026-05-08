namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Dates.PlannedAppointmentDate
{
    public class GetPlannedAppointmentDateDto
    {
        public int PlannedAppointmentDateId { get; set; }
        public string SchedulingType { get; set; }
        public int AppointmentRangeId { get; set; }
        //public GetAppointmentRangeDto AppointmentRange { get; set; }  // Injected AppointmentRange DTO
    }
}
