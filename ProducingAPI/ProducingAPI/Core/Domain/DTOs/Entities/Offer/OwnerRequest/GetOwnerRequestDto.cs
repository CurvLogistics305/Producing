namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.OwnerRequest
{
    public class GetOwnerRequestDto
    {
        public int OwnerRequestId { get; set; }
        public decimal Amount { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public ICollection<int> CostLineItemIds { get; set; }
    }
}
