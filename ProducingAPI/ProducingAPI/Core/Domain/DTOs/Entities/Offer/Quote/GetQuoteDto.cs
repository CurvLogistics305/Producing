namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Quote
{
    public class GetQuoteDto
    {
        public int QuoteId { get; set; }
        public string CreatedBy { get; set; }
        public int OwnerRequestId { get; set; }
        public int ReceiverQuoteId { get; set; }
    }
}
