using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Thresholds
{
    public class Threshold
    {
        [Key]
        public int ThresholdId { get; set; }
        public bool IsEnabled { get; set; }
        public int Value { get; set; }
    }
}
