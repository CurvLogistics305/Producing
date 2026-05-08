using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class TotalSegmentValue
    {
        [Key]
        public int TotalSegmentValueId { get; set; }
        public bool Sync { get; set; }
        public string Currency { get; set; }
        public double Value { get; set; }
    }
}
