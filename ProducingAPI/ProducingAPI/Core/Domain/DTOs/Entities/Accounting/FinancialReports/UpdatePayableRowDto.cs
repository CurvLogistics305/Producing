namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports
{
    public class UpdatePayableRowDto
    {
        public bool IsPaid { get; set; }
        public string? CheckNumber { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal? Discount { get; set; }
        public decimal? AmountPaid { get; set; }
    }
}
