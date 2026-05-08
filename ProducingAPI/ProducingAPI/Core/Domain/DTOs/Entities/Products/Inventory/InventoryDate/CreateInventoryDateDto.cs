namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.InventoryDate
{
    public class CreateInventoryDateDto
    {
        public string Type { get; set; }
        public string Value { get; set; }
        public int InventoryId { get; set; }
    }
}
