namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments
{
    public class GetPaymentDto
    {
        public int PaymentId { get; set; }
        public int? OrderProductId { get; set; }
        public int? OrderId { get; set; }
        public decimal Amount { get; set; }
        public string? CheckNumber { get; set; }
        public DateTime PaidDate { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
