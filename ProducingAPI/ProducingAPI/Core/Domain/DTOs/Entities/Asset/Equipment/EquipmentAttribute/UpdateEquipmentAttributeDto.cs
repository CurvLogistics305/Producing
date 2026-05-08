namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Equipment.EquipmentAttribute
{
    public class UpdateEquipmentAttributeDto
    {
        public string Description { get; set; }
        public bool Active { get; set; }
        public int WeightId { get; set; }
        public int TemperatureId { get; set; }
    }
}
