namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Quote
{
    public class CreateQuoteDto
    {
        public string CreatedBy { get; set; }  // UserId
        public int OwnerRequestId { get; set; }
        public int ReceiverQuoteId { get; set; }
    }
}
