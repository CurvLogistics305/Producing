using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes
{
    public class RateRangeType
    {
        [Key]
        public int RateRangeTypeId { get; set; }
        public string RateRangeValue { get; set; }

        public int RateRangeId { get; set; }

        [ForeignKey("RateRangeId")]
        public RateRange RateRange { get; set; }
    }
}
