using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Thresholds
{
    public class LateThreshold
    {
        [Key]
        public int LateThresholdId { get; set; }

        public int ApproachingThresholdId { get; set; }
        [ForeignKey("ApproachingThresholdId")]
        public Threshold Approaching { get; set; }

        public int RunningThresholdId { get; set; }
        [ForeignKey("RunningThresholdId")]
        public Threshold Running { get; set; }
    }
}
