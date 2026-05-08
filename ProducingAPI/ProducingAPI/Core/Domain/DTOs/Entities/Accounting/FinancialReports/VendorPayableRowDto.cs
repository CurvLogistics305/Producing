namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports
{
    public class VendorPayableRowDto
    {
        public int OrderId { get; set; }
        public int OrderProductId { get; set; }
        public int? DocumentNumber { get; set; }

        public DateTime ShipDate { get; set; }

        public int? VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;

        public string? ReferenceNumber { get; set; }

        public decimal Amount { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal OriginalAmount { get; set; }

        public string? Description { get; set; }

        public bool IsPaid { get; set; }
        public string? CheckNumber { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal? Discount { get; set; }
        public decimal? AmountPaid { get; set; }

        public List<VendorPaymentHistoryDto> Payments { get; set; } = [];

        // All OrderProduct IDs that were merged into this row (same vendor + pickup number).
        // Used by the batch payment flow to distribute a single payment across constituent lines.
        public List<int> ConstituentOrderProductIds { get; set; } = [];
    }
}
