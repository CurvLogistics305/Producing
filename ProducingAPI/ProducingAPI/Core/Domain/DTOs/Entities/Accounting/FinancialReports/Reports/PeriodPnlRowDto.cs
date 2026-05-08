namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports.Reports
{
    public class PeriodPnlRowDto
    {
        public string Period { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
        public decimal COGS { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal GrossMarginPct { get; set; }
    }
}
