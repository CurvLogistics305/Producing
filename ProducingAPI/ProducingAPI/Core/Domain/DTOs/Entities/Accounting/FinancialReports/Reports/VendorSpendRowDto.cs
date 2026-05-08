namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports.Reports
{
    public class VendorSpendRowDto
    {
        public int? VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;
        public int LineCount { get; set; }
        public decimal TotalCost { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalOutstanding { get; set; }
        public decimal? AvgDaysToPay { get; set; }
    }
}
