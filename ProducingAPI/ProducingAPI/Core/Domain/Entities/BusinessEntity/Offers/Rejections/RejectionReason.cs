using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Rejections
{
    public class RejectionReason
    {
        [Key]
        public int RejectionReasonId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }

        public int RejectionId { get; set; }
        [ForeignKey("RejectionId")]
        public Rejection Rejection { get; set; }
    }
}
