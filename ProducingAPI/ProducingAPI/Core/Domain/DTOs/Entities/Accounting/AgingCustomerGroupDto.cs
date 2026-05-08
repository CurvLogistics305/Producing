namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting
{
    public class AgingCustomerGroupDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        public List<AgingRowDto> Rows { get; set; } = [];

        // Totals per bucket
        public decimal Total_0_30 { get; set; }
        public decimal Total_31_45 { get; set; }
        public decimal Total_46_60 { get; set; }
        public decimal Total_61_90 { get; set; }
        public decimal Total_91_Plus { get; set; }

        public decimal TotalOutstanding { get; set; }
    }
}
