namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.Commission
{
    public class GetCommissionDto
    {
        public int CommissionId { get; set; }
        public int CommissionUserId { get; set; }
        public decimal CommissionValue { get; set; }
        public int CustomerId { get; set; }
        public bool Deleted { get; set; }
    }
}
