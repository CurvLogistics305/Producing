namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditBalance
{
    public class GetCustomerBalanceDto
    {
        public int CustomerId { get; set; }
        public GetCustomerDto? Customer { get; set; }
        public decimal Balance { get; set; }
        public bool HasCredit { get; set; }
    }
}
