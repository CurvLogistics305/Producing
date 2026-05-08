namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports.Reports
{
    public class FinancialReportDto
    {
        public FinancialSummaryDto Summary { get; set; } = new();
        public List<SalesPerformanceRowDto> SalesPerformance { get; set; } = [];
        public List<CustomerPerformanceRowDto> CustomerPerformance { get; set; } = [];
        public List<VendorSpendRowDto> VendorSpend { get; set; } = [];
    }
}
