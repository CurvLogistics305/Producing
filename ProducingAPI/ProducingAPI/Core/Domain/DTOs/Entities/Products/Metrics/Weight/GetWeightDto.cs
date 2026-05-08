namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Weight
{
    public class GetWeightDto
    {
        public int WeightId { get; set; }
        public string WeightType { get; set; }
        public decimal Net { get; set; }
        public decimal Gross { get; set; }
        public string Unit { get; set; }
        public double Amount { get; set; }  // Calculated value based on logic
    }
}
