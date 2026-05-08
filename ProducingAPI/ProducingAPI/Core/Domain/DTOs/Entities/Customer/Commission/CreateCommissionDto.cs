namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.Commission
{
    public class CreateCommissionDto
    {
        public int CommissionUserId { get; set; }
        public decimal CommissionValue { get; set; }
        public int CustomerId { get; set; }
    }
}
