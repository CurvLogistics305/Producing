using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class Margin
    {
        [Key]
        public int MarginId { get; set; }
        public decimal TotalReceivableAmount { get; set; }
        public decimal TotalPayableAmount { get; set; }
        public decimal Amount { get; set; }
        public decimal Value { get; set; }
    }
}
