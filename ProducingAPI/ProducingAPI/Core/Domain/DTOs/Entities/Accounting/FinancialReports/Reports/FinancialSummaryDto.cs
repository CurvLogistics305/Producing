namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports.Reports
{
    public class FinancialSummaryDto
    {
        public decimal TotalRevenue { get; set; }
        public decimal TotalCOGS { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal GrossMarginPct { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalReceivables { get; set; }
        public decimal TotalCollected { get; set; }
        public decimal TotalPayables { get; set; }
        public decimal TotalPaid { get; set; }
        public List<PeriodPnlRowDto> PeriodBreakdown { get; set; } = [];
    }
}
