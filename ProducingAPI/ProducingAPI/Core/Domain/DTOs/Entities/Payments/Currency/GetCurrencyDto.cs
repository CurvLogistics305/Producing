namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.Currency
{
    public class GetCurrencyDto
    {
        public int CurrencyId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
