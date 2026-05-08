namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.Commissions
{
    public class CommissionFlatDto
    {
        public int OrderId { get; set; }

        public int? LegacyPO { get; set; }

        public DateTime ShipDate { get; set; }

        public string SalesPersonId { get; set; } = null!;
        public string SalesPersonName { get; set; } = null!;
        public decimal CommissionRate { get; set; }

        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = null!;

        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public decimal Quantity { get; set; }
    }
}
