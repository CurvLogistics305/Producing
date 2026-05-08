namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RateRange
{
    public class GetRateRangeDto
    {
        public int RateRangeId { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public ICollection<int> RateRangeTypeIds { get; set; } // Injected RateRangeType DTO
    }
}
