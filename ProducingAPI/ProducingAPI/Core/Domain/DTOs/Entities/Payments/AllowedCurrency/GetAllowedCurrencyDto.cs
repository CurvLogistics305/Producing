namespace ProducingAPI.Core.Domain.DTOs.Entities.Payments.AllowedCurrency
{
    public class GetAllowedCurrencyDto
    {
        public int AllowedCurrencyId { get; set; }
        public int Key { get; set; }
        public string Value { get; set; }
        public string DisplayName { get; set; }
        public bool DefaultCurrency { get; set; }
        public int CustomerId { get; set; }
    }
}
