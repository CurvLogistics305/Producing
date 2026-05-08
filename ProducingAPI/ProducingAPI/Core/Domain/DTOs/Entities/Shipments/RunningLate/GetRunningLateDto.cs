namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.RunningLate
{
    public class GetRunningLateDto
    {
        public int RunningLateId { get; set; }
        public string LateType { get; set; }
        public int LateDuration { get; set; }
        public string LateDurationString { get; set; }
        public int LocationId { get; set; } //a.k.a NextLocation
        //public GetLocationDto NextLocation { get; set; }  // Injected Location DTO
        public string NextLocationType { get; set; }
        public string NextLocationEta { get; set; }
        public string NextLocationTimeZone { get; set; }
        public string NextLocationName { get; set; }
        public string NextLocationEtaDate { get; set; }
        public string NextLocationAppointmentDate { get; set; }
        public string NextLocationAppointment { get; set; }
        public int LateThresholdId { get; set; }  // Injected LateThreshold DTO
        public bool IsApproachingLate { get; set; }
        public string StatusKey { get; set; }
        public string LastUpdatedOn { get; set; }
    }
}
