using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures
{
    public class Temperature
    {
        [Key]
        public int TemperatureId { get; set; }

        public string TemperatureName { get; set; }

        [Required]
        public decimal Temp { get; set; }

        [Required]
        public string Unit { get; set; }

        public double Max { get; set; }
        public double Min { get; set; }

        public int TemperatureStatusId { get; set; }
        [ForeignKey("TemperatureStatusId")]
        public TemperatureStatus TemperatureStatus { get; set; }

        public ICollection<EquipmentAttribute> EquipmentAttributes { get; set; }
    }
}
