namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Drivers
{
    public class GetDriverDto
    {
        public int DriverId { get; set; }
        public int ContactInfoId { get; set; }
        //public GetContactInfoDto ContactInfo { get; set; }  // Injected ContactInfo DTO
        public bool SendInvite { get; set; }
        public string TrackingMethod { get; set; }
        public string SegmentId { get; set; }
        public string DriverAssignmentStatus { get; set; }
        public int DriverAssignmentId { get; set; }
        public int InvitationId { get; set; }
        //public GetInvitationDto Invitation { get; set; }  // Injected Invitation DTO
    }
}
