using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers
{
    public class Commission
    {
        [Key]
        public int CommissionId { get; set; }

        public int CommissionUserId { get; set; }

        [ForeignKey("CommissionUserId")]
        public CommissionUser User { get; set; }

        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public decimal CommissionValue { get; set; }
        public bool Deleted { get; set; }
    }
}
