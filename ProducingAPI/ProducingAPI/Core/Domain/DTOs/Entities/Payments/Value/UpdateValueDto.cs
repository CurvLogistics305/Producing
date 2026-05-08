namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Value
{
    public class UpdateValueDto
    {
        public decimal Amount { get; set; }
        public int CurrencyId { get; set; }
    }
}
