using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments
{
    public class EquipmentAttribute
    {
        [Key]
        public int EquipmentAttributeId { get; set; }

        public string Description { get; set; }
        public bool Active { get; set; }

        public int WeightId { get; set; }
        [ForeignKey("WeightId")]
        public Weight Weight { get; set; }

        public int TemperatureId { get; set; }
        [ForeignKey("TemperatureId")]
        public Temperature Temperature { get; set; }
    }
}
