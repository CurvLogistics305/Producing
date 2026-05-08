namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Drivers
{
    public class CreateDriverDto
    {
        public int ContactInfoId { get; set; }

        public bool SendInvite { get; set; }

        public string TrackingMethod { get; set; }
        public string SegmentId { get; set; }
        public string DriverAssignmentStatus { get; set; }
        public int DriverAssignmentId { get; set; }
        public int InvitationId { get; set; }
    }
}
