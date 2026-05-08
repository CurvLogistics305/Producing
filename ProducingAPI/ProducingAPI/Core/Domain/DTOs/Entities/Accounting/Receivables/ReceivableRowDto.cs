namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Receivables
{
    public class ReceivableRowDto
    {
        public int OrderId { get; set; }
        public int? LegacyPO { get; set; }
        public DateTime ShipDate { get; set; }

        public int? BuyerCustomerId { get; set; }
        public string BuyerCustomerName { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        public bool IsReceived { get; set; }
        public string? ReceivedCheckNumber { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public decimal? ReceivedDiscount { get; set; }
        public decimal? AmountReceived { get; set; }

        public List<ReceivablePaymentHistoryDto> Payments { get; set; } = [];
    }
}
