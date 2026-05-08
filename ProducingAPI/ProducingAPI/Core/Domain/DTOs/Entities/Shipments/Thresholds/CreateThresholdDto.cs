namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Thresholds
{
    public class CreateThresholdDto
    {
        public bool IsEnabled { get; set; }
        public int Value { get; set; }
    }
}
