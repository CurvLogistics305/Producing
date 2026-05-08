namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Invoice
{
    public class GetInvoiceDto
    {
        public int InvoiceId { get; set; }
        public string Status { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal Amount { get; set; }
        public decimal DeductionAmount { get; set; }
        public int OrderId { get; set; }
        public string OrderCustomId { get; set; }  // Display custom identifier of the order
        public decimal SalesCostWeight { get; set; }
        public decimal GrossNetPallet { get; set; }
        public decimal MarginProfitCartons { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsFullyPaid { get; set; }
        public int DocumentId { get; set; }
        public ICollection<int> PaymentIds { get; set; }
    }
}
