using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Rejections
{
    public class Rejection
    {
        [Key]
        public int RejectionId { get; set; }
        public string Message { get; set; }

        public ICollection<RejectionReason> Reasons { get; set; }
    }
}
