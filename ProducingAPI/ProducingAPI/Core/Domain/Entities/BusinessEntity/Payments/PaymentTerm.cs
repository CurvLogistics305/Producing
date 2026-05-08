using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class PaymentTerm
    {
        [Key]
        public int PaymentTermId { get; set; }

        public string Name { get; set; }

        [Required]
        public string Terms { get; set; } // Details of the payment terms

        public string PaymentTermType { get; set; }
        public bool Default { get; set; }

        public int PaymentMethodId { get; set; }
        [ForeignKey("PaymentMethodId")]
        public PaymentMethod PaymentMethod { get; set; }

        public int DaysToPay { get; set; }
        public string Category { get; set; }

        public bool Active { get; set; }
        public bool Deleted { get; set; }

        public ICollection<Billing> Billings { get; set; }
    }
}
