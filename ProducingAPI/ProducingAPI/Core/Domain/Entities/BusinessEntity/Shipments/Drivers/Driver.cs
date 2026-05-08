using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Drivers
{
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }

        public int ContactInfoId { get; set; }
        [ForeignKey("ContactInfoId")]
        public ContactInfo ContactInfo { get; set; }

        public bool SendInvite { get; set; }

        public string TrackingMethod { get; set; }
        public string SegmentId { get; set; }

        public string DriverAssignmentStatus { get; set; }
        public int DriverAssignmentId { get; set; }
        public int InvitationId { get; set; }
        [ForeignKey("InvitationId")]
        public Invitation Invitation { get; set; }
    }
}
