namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.TotalSegmentValue
{
    public class CreateTotalSegmentValueDto
    {
        public bool Sync { get; set; }
        public string Currency { get; set; }
        public double Value { get; set; }
    }
}
