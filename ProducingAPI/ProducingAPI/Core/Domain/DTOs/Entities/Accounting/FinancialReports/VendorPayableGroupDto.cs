namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports
{
    public class VendorPayableGroupDto
    {
        public int? VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;

        public List<VendorPayableRowDto> Rows { get; set; } = [];

        public decimal TotalAmount { get; set; }
        public decimal TotalOriginal { get; set; }
        public decimal TotalPaid { get; set; }
        public decimal TotalRemaining { get; set; }
    }
}
