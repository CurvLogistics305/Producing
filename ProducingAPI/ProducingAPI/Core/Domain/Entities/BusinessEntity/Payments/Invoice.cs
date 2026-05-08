using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments
{
    public class Invoice
    {
        [Key]
        public int InvoiceId { get; set; }

        public string Status { get; set; }

        [Required]
        public string InvoiceNumber { get; set; }

        public decimal Amount { get; set; }
        public decimal DeductionAmount { get; set; }

        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        public decimal SalesCostWeight { get; set; }
        public decimal GrossNetPallet { get; set; }
        public decimal MarginProfitCartons { get; set; }

        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }

        public bool IsFullyPaid { get; set; }

        public int DocumentId { get; set; }
        [ForeignKey("DocumentId")]
        public Document Document { get; set; }

    }
}
