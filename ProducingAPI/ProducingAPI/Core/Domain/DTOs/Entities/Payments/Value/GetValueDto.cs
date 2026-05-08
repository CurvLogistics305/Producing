namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Value
{
    public class GetValueDto
    {
        public int ValueId { get; set; }
        public decimal Amount { get; set; }
        public int CurrencyId { get; set; }
    }
}
