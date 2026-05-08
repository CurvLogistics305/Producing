using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public PaymentType Type { get; set; }

        // Payable: FK to OrderProduct
        public int? OrderProductId { get; set; }
        [ForeignKey("OrderProductId")]
        public OrderProduct? OrderProduct { get; set; }

        // Receivable: FK to Order
        public int? OrderId { get; set; }
        [ForeignKey("OrderId")]
        public Order? Order { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string? CheckNumber { get; set; }

        [Required]
        public DateTime PaidDate { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
