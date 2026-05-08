using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages
{
    public class ProductPickUpLocation
    {
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        public int PickUpLocationId { get; set; }
        [ForeignKey("PickUpLocationId")]
        public PickUpLocation PickUpLocation { get; set; }
    }
}
