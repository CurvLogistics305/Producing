using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Metrics
{
    public class Quantity
    {
        [Key]
        public int QuantityId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Unit { get; set; }
    }
}
