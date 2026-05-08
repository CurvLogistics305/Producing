namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.Rejection
{
    public class CreateRejectionDto
    {
        public string Message { get; set; }
        public ICollection<int> RejectionReasonIds { get; set; }
    }
}
