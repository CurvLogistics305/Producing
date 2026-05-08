namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Quote.ReceiverQuote
{
    public class CreateReceiverQuoteDto
    {
        public decimal Amount { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public ICollection<int> CostLineItemIds { get; set; }
    }
}
