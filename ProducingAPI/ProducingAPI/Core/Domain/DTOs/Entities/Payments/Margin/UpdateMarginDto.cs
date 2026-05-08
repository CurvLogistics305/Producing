namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Margin
{
    public class UpdateMarginDto
    {
        public decimal TotalReceivableAmount { get; set; }
        public decimal TotalPayableAmount { get; set; }
        public decimal Amount { get; set; }
        public decimal Value { get; set; }
    }
}
