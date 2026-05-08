namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.Routes.RateRange
{
    public class UpdateRateRangeDto
    {
        public int Min { get; set; }

        public int Max { get; set; }

        public ICollection<int> RateRangeTypeIds { get; set; } // Related RateRangeType IDs
    }
}
