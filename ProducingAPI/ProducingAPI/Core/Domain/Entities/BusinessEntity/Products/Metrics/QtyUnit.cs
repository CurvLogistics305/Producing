using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics
{
    public class QtyUnit
    {
        [Key]
        public int QtyUnitId { get; set; }

        public string Key { get; set; }
        public string Value { get; set; }
    }
}
