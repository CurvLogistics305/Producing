using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Equipments
{
    public class Equipment
    {
        [Key]
        public int EquipmentId { get; set; }
        public string EquipmentType { get; set; }
        public int Qty { get; set; }
        public string Size { get; set; }

        public int EquipmentAttributeId { get; set; }
        [ForeignKey("EquipmentAttributeId")]
        public EquipmentAttribute EquipmentAttributes { get; set; }
    }
}
