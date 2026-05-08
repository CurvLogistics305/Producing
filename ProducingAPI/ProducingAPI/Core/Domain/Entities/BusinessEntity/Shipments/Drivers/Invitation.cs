using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Drivers
{
    public class Invitation
    {
        [Key]
        public int InvitationId { get; set; }
        public string Status { get; set; }
        public DateTime SentTime { get; set; }
    }
}
