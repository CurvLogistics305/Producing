using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs
{
    public class CostLineItem
    {
        [Key]
        public int CostLineItemId { get; set; }

        [Required]
        public string Type { get; set; } // e.g., 'Service - per mile'

        public string Code { get; set; }

        public string RateQualifier { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public int Qty { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public bool Billable { get; set; }

        public string Notes { get; set; }

        public int CostId { get; set; }

        [ForeignKey("CostId")]
        public Cost Cost { get; set; }
    }
}
