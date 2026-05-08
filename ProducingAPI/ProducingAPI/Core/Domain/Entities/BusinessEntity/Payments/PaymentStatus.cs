using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class PaymentStatus
    {
        [Key]
        public int PaymentStatusId { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
