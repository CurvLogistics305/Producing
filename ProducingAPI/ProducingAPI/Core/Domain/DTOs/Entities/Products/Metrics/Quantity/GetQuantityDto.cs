namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Quantity
{
    public class GetQuantityDto
    {
        public int QuantityId { get; set; }
        public decimal Amount { get; set; }
        public string Unit { get; set; }
    }
}
