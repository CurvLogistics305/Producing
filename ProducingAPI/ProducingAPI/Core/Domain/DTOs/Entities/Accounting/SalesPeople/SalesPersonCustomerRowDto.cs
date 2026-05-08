namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople
{
    public class SalesPersonCustomerRowDto
    {
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal GrossMarginPct { get; set; }
    }
}
