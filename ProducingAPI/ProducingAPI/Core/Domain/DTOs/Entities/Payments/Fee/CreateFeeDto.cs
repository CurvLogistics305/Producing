namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Fee
{
    public class CreateFeeDto
    {
        public string Name { get; set; }
        public decimal Value { get; set; }

        public int PaymentId { get; set; }
    }
}
