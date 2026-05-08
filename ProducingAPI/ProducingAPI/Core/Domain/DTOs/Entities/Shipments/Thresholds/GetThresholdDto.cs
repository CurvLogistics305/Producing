namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Thresholds
{
    public class GetThresholdDto
    {
        public int ThresholdId { get; set; }
        public bool IsEnabled { get; set; }
        public int Value { get; set; }
    }
}
