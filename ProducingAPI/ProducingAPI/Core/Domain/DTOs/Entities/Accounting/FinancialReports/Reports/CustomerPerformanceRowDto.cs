namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports.Reports
{
    public class CustomerPerformanceRowDto
    {
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal GrossMarginPct { get; set; }
        public decimal OutstandingBalance { get; set; }
        public decimal? AvgDaysToCollect { get; set; }
        public decimal CreditBalance { get; set; }
    }
}
