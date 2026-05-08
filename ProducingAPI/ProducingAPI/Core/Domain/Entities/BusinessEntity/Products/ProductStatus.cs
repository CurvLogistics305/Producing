using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products
{
    public class ProductStatus
    {
        [Key]
        public int ProductStatusId { get; set; }
        public string StatusName { get; set; }
        public string Notes { get; set; }
    }
}
