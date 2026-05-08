namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables
{
    public class ReceivablePaymentHistoryDto
    {
        public int PaymentId { get; set; }
        public decimal Amount { get; set; }
        public string? CheckNumber { get; set; }
        public DateTime PaidDate { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
