using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class RateRange
    {
        [Key]
        public int RateRangeId { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }

        public ICollection<RateRangeType> RateRangeTypes { get; set; }
    }
}
