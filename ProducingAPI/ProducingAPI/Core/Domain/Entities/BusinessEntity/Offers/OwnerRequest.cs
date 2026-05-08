using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers
{
    public class OwnerRequest
    {
        [Key]
        public int OwnerRequestId { get; set; }
        public decimal Amount { get; set; }
        public DateTime LastUpdatedOn { get; set; }

        public ICollection<CostLineItem> CostLineItems { get; set; }
    }
}
