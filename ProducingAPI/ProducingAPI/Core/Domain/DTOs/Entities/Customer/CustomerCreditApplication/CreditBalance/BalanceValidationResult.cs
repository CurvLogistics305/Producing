namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditBalance
{
    public class BalanceValidationResult
    {
        public bool CanAfford { get; set; }
        public decimal CurrentBalance { get; set; }
        public decimal RequiredAmount { get; set; }
        public decimal RemainingBalance { get; set; }
        public string? Message { get; set; }
    }
}
