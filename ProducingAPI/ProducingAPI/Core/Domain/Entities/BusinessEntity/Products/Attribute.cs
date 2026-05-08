using ProducingAPI.Core.Domain.Entities.Products;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products
{
    public class Attribute
    {
        [Key]
        public int AttributeId { get; set; }

        [Required]
        public string Name { get; set; }

        public bool Value { get; set; }

        public ICollection<ProductAttribute> ProductAttributes { get; set; }
    }
}
