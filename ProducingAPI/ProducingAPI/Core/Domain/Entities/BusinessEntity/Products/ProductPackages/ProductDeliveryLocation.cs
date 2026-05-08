using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages
{
    public class ProductDeliveryLocation
    {
        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; }

        public int DeliveryLocationId { get; set; }
        [ForeignKey("DeliveryLocationId")]
        public DeliveryLocation DeliveryLocation { get; set; }
    }
}
