namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.Commission
{
    public class UpdateCommissionDto
    {
        public decimal CommissionValue { get; set; }
        public int CustomerId { get; set; }
        public bool Deleted { get; set; }
    }
}
