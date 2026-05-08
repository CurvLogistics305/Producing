using ProducingAPI.Core.Domain.DTOs.Entities.Payments.Currency;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Value
{
    public class CreateValueDto
    {
        public decimal Amount { get; set; }
        public int? CurrencyId { get; set; }

        public CreateCurrencyDto Currency { get; set; }
    }
}
