using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders
{
    public class OrderStatus
    {
        [Key]
        public int OrderStatusId { get; set; }

        [Required]
        public string Name { get; set; } // e.g., 'Order', 'Pre-Stage', 'In-Transit', 'Shipped', 'Hold', 'Posted'
    }
}
