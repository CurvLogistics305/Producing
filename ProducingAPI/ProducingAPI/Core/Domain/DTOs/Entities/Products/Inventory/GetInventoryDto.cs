namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Inventory
{
    public class GetInventoryDto
    {
        public int InventoryId { get; set; }
        public string CustomId { get; set; }
        public string LotNumber { get; set; }
        public bool IsDepleted { get; set; }
        public string LotCode { get; set; }
        public string LotLocation { get; set; }
        public string QualityCode { get; set; }
        public int CustomerId { get; set; }
        public int LocationId { get; set; }
        public int ProductId { get; set; }
        public ICollection<int> InventoryDateIds { get; set; }
        public ICollection<int> VariantIds { get; set; }
        public ICollection<int> HoldCodeVariantIds { get; set; }

        public bool Deleted { get; set; }
    }
}
