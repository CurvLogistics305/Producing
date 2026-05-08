namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.TotalSegmentValue
{
    public class GetTotalSegmentValueDto
    {
        public int TotalSegmentValueId { get; set; }
        public bool Sync { get; set; }
        public string Currency { get; set; }
        public double Value { get; set; }
    }
}
