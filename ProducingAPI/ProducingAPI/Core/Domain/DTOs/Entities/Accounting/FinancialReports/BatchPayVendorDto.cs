namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports
{
    public class BatchPayVendorDto
    {
        public string CheckNumber { get; set; } = string.Empty;
        public DateTime PaidDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<PayableAllocationDto> Allocations { get; set; } = [];
    }

    public class PayableAllocationDto
    {
        public int OrderProductId { get; set; }
        public decimal Amount { get; set; }
        public List<int>? ConstituentOrderProductIds { get; set; }
    }
}
