using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }
        public string CustomId { get; set; }
        public bool Deleted { get; set; }
        public string LotNumber { get; set; }
        public bool IsDepleted { get; set; }
        public string LotCode { get; set; }
        public string LotLocation { get; set; }
        public string QualityCode { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public int LocationId { get; set; }
        [ForeignKey("LocationId")]
        public Location Location { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        public ICollection<InventoryDate> InventoryDates { get; set; }
        public ICollection<Variant> Variants { get; set; }
        public ICollection<HoldCodeVariant> HoldCodeVariants { get; set; }
    }
}
