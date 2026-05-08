namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments
{
    public class CreatePaymentDto
    {
        public int OrderProductId { get; set; }
        public decimal Amount { get; set; }
        public string? CheckNumber { get; set; }
        public DateTime PaidDate { get; set; }
        public string? Notes { get; set; }
    }
}
