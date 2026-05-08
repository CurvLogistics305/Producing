using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory
{
    public class HoldCodeVariant
    {
        [Key]
        public int HoldCodeVariantId { get; set; }
        public int Qty { get; set; }

        public int HoldCodeId { get; set; }
        [ForeignKey("HoldCodeId")]
        public HoldCode HoldCode { get; set; }

        public int InventoryId { get; set; }
        [ForeignKey("InventoryId")]
        public Inventory Inventory { get; set; }

        public ICollection<Quantity> QtyUnits { get; set; }
        public ICollection<Weight> Weights { get; set; }
    }
}
