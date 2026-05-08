using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory
{
    public class Variant
    {
        [Key]
        public int VariantId { get; set; }
        public int Qty { get; set; }
        public string Type { get; set; }
        public string QtyType { get; set; }
        public bool Deleted { get; set; }

        public int InventoryId { get; set; }
        [ForeignKey("InventoryId")]
        public Inventory Inventory { get; set; }

        public int? WeightId { get; set; }

        [ForeignKey("WeightId")]
        public Weight Weight { get; set; }

        //public ICollection<Quantity> QuantityUnits { get; set; }
        //public ICollection<Weight> Weights { get; set; }
    }
}
