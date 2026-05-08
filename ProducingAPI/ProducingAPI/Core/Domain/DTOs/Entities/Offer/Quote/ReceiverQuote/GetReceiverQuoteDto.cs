namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Quote.ReceiverQuote
{
    public class GetReceiverQuoteDto
    {
        public int ReceiverQuoteId { get; set; }
        public decimal Amount { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public ICollection<int> CostLineItemIds { get; set; }
    }
}
