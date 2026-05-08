using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Quotes
{
    public class Quote
    {
        [Key]
        public int QuoteId { get; set; }

        public string CreatedBy { get; set; }
        [ForeignKey("CreatedBy")]
        public User User { get; set; }

        public int OwnerRequestId { get; set; }
        [ForeignKey("OwnerRequestId")]
        public OwnerRequest OwnerRequest { get; set; }

        public int ReceiverQuoteId { get; set; }
        [ForeignKey("ReceiverQuoteId")]
        public ReceiverQuote ReceiverQuote { get; set; }
    }
}
