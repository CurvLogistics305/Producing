using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class Fee
    {
        [Key]
        public int FeeId { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }

        public int PaymentId { get; set; }
        [ForeignKey("PaymentId")]
        public Payment Payment { get; set; }
    }
}
