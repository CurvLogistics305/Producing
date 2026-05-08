namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Equipment
{
    public class GetEquipmentDto
    {
        public int EquipmentId { get; set; }
        public string EquipmentType { get; set; }
        public int Qty { get; set; }
        public string Size { get; set; }

        // Foreign key to retrieve associated EquipmentAttribute details
        public int EquipmentAttributeId { get; set; }
    }
}
