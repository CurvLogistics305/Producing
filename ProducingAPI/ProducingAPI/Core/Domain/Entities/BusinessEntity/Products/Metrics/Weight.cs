using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics
{
    public class Weight
    {
        [Key]
        public int WeightId { get; set; }
        public string WeightType { get; set; }

        [Required]
        public decimal Net { get; set; }

        [Required]
        public decimal Gross { get; set; }

        [Required]
        public string Unit { get; set; }
        public double Amount { get; set; }

        public ICollection<EquipmentAttribute> EquipmentAttributes { get; set; }
    }
}
