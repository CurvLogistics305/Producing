namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.InventoryDate
{
    public class GetInventoryDateDto
    {
        public int InventoryDateId { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public int InventoryId { get; set; }
        public bool Deleted { get; set; }
    }
}
