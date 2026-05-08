namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Thresholds.LateThreshold
{
    public class CreateLateThresholdDto
    {
        public int ApproachingThresholdId { get; set; }
        public int RunningThresholdId { get; set; }
    }
}
