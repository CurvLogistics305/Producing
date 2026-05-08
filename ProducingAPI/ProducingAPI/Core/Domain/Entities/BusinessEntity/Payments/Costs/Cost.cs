using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs
{
    public class Cost
    {
        [Key]
        public int CostId { get; set; }

        [Required]
        public string Type { get; set; } // e.g., 'Service', 'Accessorial'

        public string Notes { get; set; }

        public decimal SubTotal { get; set; }
        //public decimal TotalTax { get; set; }
        [Required]
        public decimal Amount { get; set; }
        public decimal TotalAmount { get; set; }

        [Required]
        public bool Billable { get; set; }

        [Required]
        public string Description { get; set; }

        public ICollection<CostLineItem> CostLineItems { get; set; }

        public ICollection<OrderCost> OrderCosts { get; set; }
    }
}
