using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders
{
    public class OrderType
    {
        [Key]
        public int OrderTypeId { get; set; }

        [Required]
        public string Name { get; set; } // e.g., 'Purchase Order', 'Sales Order'
    }
}
