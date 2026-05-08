using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.Products
{
    public class ProductAttribute
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int AttributeId { get; set; }
        [ForeignKey("AttributeId")]
        public BusinessEntity.Products.Attribute Attribute { get; set; }
    }
}
