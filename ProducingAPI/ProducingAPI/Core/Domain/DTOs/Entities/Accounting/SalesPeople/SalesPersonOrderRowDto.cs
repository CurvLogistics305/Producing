namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople
{
    public class SalesPersonOrderRowDto
    {
        public int OrderId { get; set; }
        public int? LegacyPO { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime? ShipDate { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public int StatusId { get; set; }
        public decimal Revenue { get; set; }
        public decimal COGS { get; set; }
        public decimal GrossProfit { get; set; }
    }
}
