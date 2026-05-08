namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables
{
    public class ReceivableCustomerGroupDto
    {
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;

        public List<ReceivableRowDto> Rows { get; set; } = [];

        public decimal TotalAmount { get; set; }
        public decimal TotalOriginal { get; set; }
        public decimal TotalReceived { get; set; }
        public decimal TotalOutstanding { get; set; }
    }
}
