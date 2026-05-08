namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting
{
    public class AgingFlatDto
    {
        public int OrderId { get; set; }
        public int? LegacyPO { get; set; }
        public string CustomerPO { get; set; }
        public DateTime ShipDate { get; set; }

        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

        public string? InvoiceNumber { get; set; }

        public decimal Amount { get; set; }
    }
}
