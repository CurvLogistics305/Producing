namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Metrics.Dimension
{
    public class GetDimensionDto
    {
        public int DimensionId { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string Unit { get; set; }
    }
}
