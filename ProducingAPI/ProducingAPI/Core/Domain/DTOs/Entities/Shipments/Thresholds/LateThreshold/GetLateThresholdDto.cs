namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Thresholds.LateThreshold
{
    public class GetLateThresholdDto
    {
        public int LateThresholdId { get; set; }
        public int ApproachingThresholdId { get; set; }
        //public GetThresholdDto Approaching { get; set; } // Injected Threshold DTO
        public int RunningThresholdId { get; set; }
        //public GetThresholdDto Running { get; set; } // Injected Threshold DTO
    }
}
