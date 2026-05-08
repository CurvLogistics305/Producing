namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.FinancialReports
{
    public class VendorPayableFlatDto
    {
        public List<VendorPaymentHistoryDto> Payments { get; set; } = [];
        public int OrderId { get; set; }
        public int OrderProductId { get; set; }
        public int? DocumentNumber { get; set; }

        public DateTime ShipDate { get; set; }

        public int? VendorId { get; set; }
        public string VendorName { get; set; } = string.Empty;

        public string? PickupNumber { get; set; }

        public decimal OrderedQuantity { get; set; }
        public decimal Cost { get; set; }

        public decimal Amount { get; set; }

        public DateTime? DueDate { get; set; }

        public decimal OriginalAmount { get; set; }

        public string? Description { get; set; }

        public string? PaymentTerms { get; set; }

        public bool IsPaid { get; set; }
        public string? CheckNumber { get; set; }
        public DateTime? PaidDate { get; set; }
        public decimal? Discount { get; set; }
        public decimal? AmountPaid { get; set; }
    }
}
