namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Drivers.Invitation
{
    public class GetInvitationDto
    {
        public int InvitationId { get; set; }
        public string Status { get; set; }
        public DateTime SentTime { get; set; }
    }
}
