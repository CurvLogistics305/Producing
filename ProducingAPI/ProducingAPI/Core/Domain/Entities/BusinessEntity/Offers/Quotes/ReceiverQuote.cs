using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments.Costs;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Quotes
{
    public class ReceiverQuote
    {
        [Key]
        public int ReceiverQuoteId { get; set; }
        public decimal Amount { get; set; }
        public DateTime LastUpdatedOn { get; set; }

        public ICollection<CostLineItem> CostLineItems { get; set; }
    }
}
