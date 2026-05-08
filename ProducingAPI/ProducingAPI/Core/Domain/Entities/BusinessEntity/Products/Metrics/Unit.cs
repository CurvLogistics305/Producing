using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics
{
    public class Unit
    {
        [Key]
        public int UnitId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
