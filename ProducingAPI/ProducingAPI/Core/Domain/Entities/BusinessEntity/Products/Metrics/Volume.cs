using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics
{
    public class Volume
    {
        [Key]
        public int VolumeId { get; set; }
        public int Value { get; set; }

        public int UnitId { get; set; }
        [ForeignKey("UnitId")]
        public Unit Unit { get; set; }
    }
}
