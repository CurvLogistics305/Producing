using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products
{
    public class SpecialCondition
    {
        [Key]
        public int SpecialConditionId { get; set; }
        public bool IsHazmat { get; set; }
        public bool IsOdorSensitive { get; set; }
        public bool IsPerishable { get; set; }
    }
}
