namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Rejection
{
    public class GetRejectionDto
    {
        public int RejectionId { get; set; }
        public string Message { get; set; }
        public ICollection<int> RejectionReasonIds { get; set; }
    }
}
