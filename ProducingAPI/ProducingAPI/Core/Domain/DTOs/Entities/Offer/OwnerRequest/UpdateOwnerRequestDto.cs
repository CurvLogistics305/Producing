namespace ProducingAPI.Core.Domain.DTOs.Entities.Offer.OwnerRequest
{
    public class UpdateOwnerRequestDto
    {
        public decimal Amount { get; set; }
        public DateTime LastUpdatedOn { get; set; }
        public ICollection<int> CostLineItemIds { get; set; }
    }
}
