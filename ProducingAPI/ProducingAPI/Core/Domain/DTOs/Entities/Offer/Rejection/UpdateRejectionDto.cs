namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Rejection
{
    public class UpdateRejectionDto
    {
        public string Message { get; set; }
        public ICollection<int> RejectionReasonIds { get; set; }
    }
}
