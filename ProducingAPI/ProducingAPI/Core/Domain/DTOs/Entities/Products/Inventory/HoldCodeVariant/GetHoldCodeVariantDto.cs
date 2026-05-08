namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.HoldCodeVariant
{
    public class GetHoldCodeVariantDto
    {
        public int HoldCodeVariantId { get; set; }
        public int Qty { get; set; }
        public int HoldCodeId { get; set; }
        public int InventoryId { get; set; }
        public ICollection<int> QtyUnitIds { get; set; }
        public ICollection<int> WeightIds { get; set; }
    }
}
