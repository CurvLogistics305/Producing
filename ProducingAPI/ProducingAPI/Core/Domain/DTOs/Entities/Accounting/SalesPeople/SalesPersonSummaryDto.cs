namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople
{
    public class SalesPersonSummaryDto
    {
        public decimal Revenue { get; set; }
        public decimal COGS { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal GrossMarginPct { get; set; }
        public decimal CommissionEarned { get; set; }
        public int PostedOrderCount { get; set; }
        public int TotalOrderCount { get; set; }
        public int SharedOrderCount { get; set; }
        public List<SalesPersonPeriodRowDto> PeriodBreakdown { get; set; } = [];
        public List<SalesPersonCustomerRowDto> TopCustomers { get; set; } = [];
    }
}
