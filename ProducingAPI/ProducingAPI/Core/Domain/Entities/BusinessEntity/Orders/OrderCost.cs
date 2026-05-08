using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders
{
    public class OrderCost
    {
        [Key]
        public int OrderCostId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [ForeignKey("OrderId")]
        public Order Order { get; set; }

        [Required]
        public int CostId { get; set; }

        [ForeignKey("CostId")]
        public Cost Cost { get; set; }

        public DateTime AppliedOn { get; set; } = DateTime.UtcNow;
    }
}
