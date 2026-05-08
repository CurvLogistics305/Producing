namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting
{
    public class AgingRowDto
    {
        public int OrderId { get; set; }

        public string? PickupNumber { get; set; }
        public int? LegacyPO { get; set; }
        public string? CustomerPONumber { get; set; }
        public DateTime? ShipDate { get; set; }

        public decimal Amount { get; set; }
        public int DaysOld { get; set; }

        public decimal? Bucket_0_30 { get; set; }
        public decimal? Bucket_31_45 { get; set; }
        public decimal? Bucket_46_60 { get; set; }
        public decimal? Bucket_61_90 { get; set; }
        public decimal? Bucket_91_Plus { get; set; }
    }
}
