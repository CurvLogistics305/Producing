namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Weight
{
    public class CreateWeightDto
    {
        public string WeightType { get; set; }
        public decimal Net { get; set; }
        public decimal Gross { get; set; }
        public string Unit { get; set; }
        public double Amount { get; set; }  // Optional, calculated later
    }
}
