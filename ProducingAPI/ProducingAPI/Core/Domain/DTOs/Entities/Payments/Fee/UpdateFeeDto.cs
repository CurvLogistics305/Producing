namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Fee
{
    public class UpdateFeeDto
    {
        public string Name { get; set; }
        public decimal Value { get; set; }
        public int PaymentId { get; set; }
    }
}
