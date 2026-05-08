using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products
{
    public class ProductDetail
    {
        [Key]
        public int ProductDetailId { get; set; }
        public string DetailType { get; set; }
        public string Value { get; set; }
        public string StringValue { get; set; }
        public string LookUpValue { get; set; }

        public int ProductId { get; set; }
        [ForeignKey("ProductId")]
        public Product Product { get; set; }
    }
}
