namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory.Variant
{
    public class GetVariantDto
    {
        public int VariantId { get; set; }
        public int Qty { get; set; }
        public string QtyType { get; set; }
        public string Type { get; set; }
        public int? WeightId { get; set; }
        public bool Deleted { get; set; }
    }
}
