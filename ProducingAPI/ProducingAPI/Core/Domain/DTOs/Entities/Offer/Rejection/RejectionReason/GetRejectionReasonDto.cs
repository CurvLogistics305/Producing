namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Rejection.RejectionReason
{
    public class GetRejectionReasonDto
    {
        public int RejectionReasonId { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
