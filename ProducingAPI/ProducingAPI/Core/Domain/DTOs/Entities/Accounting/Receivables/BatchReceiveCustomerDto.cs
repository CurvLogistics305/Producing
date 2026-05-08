namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables
{
    public class BatchReceiveCustomerDto
    {
        public string CheckNumber { get; set; } = string.Empty;
        public DateTime ReceivedDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<ReceivableAllocationDto> Allocations { get; set; } = [];
    }

    public class ReceivableAllocationDto
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
    }
}
