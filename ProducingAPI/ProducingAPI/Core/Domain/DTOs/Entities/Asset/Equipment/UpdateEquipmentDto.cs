namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Equipment
{
    public class UpdateEquipmentDto
    {
        public string EquipmentType { get; set; }
        public int Qty { get; set; }
        public string Size { get; set; }

        // Foreign key to associate with EquipmentAttribute
        public int EquipmentAttributeId { get; set; }
    }
}
