namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Fee
{
    public class GetFeeDto
    {
        public int FeeId { get; set; }
        public string Name { get; set; }
        public decimal Value { get; set; }
        public int PaymentId { get; set; }
    }
}
