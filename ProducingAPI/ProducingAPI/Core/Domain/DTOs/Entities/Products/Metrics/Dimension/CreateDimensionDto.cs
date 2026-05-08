namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Dimension
{
    public class CreateDimensionDto
    {
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string Unit { get; set; }
    }
}
