namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer
{
    public class UpdateOfferDto
    {
        public string CustomId { get; set; }
        public string OfferType { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public DateTime RespondedDate { get; set; }
        public int NumberOfVisits { get; set; }
        public bool Uncounterable { get; set; }
        public bool Hod { get; set; }
        public string CreatedBy { get; set; }  // UserId
        public int AccountDetailId { get; set; }
        public int OriginId { get; set; }
        public int DestinationId { get; set; }
        public int PickUpDateId { get; set; }
        public int DeliveryDateId { get; set; }
        public int TransportationId { get; set; }
        public int CurrencyId { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int WithdrawalId { get; set; }
        public int RejectionId { get; set; }
        public int CommentId { get; set; }
        public string RequestSourceType { get; set; }
        public string SourceRoutingGuideId { get; set; }
        public string RoutingGuideCustomId { get; set; }
        public string RoutingGuideName { get; set; }
    }
}
