using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory
{
    public class InventoryDate
    {
        [Key]
        public int InventoryDateId { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public bool Deleted { get; set; }

        public int InventoryId { get; set; }
        [ForeignKey("InventoryId")]
        public Inventory Inventory { get; set; }
    }
}
