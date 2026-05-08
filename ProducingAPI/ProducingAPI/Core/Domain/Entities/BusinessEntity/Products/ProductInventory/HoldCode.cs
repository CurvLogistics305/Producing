using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory
{
    public class HoldCode
    {
        [Key]
        public int HoldCodeId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
    }
}
