namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Commissions
{
    public class CommissionGroupDto
    {
        public string SalesPersonId { get; set; }
        public string SalesPersonName { get; set; } = null!;

        public List<CommissionRowDto> Rows { get; set; } = [];

        public decimal TotalCommission { get; set; }
    }
}
