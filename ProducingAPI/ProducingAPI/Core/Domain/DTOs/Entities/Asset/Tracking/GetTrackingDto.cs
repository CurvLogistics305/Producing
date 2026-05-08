namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Tracking
{
    public class GetTrackingDto
    {
        public int TrackingId { get; set; }
        public string Description { get; set; }
        public string Source { get; set; }
        public int Frequency { get; set; }
        public bool IsTracking { get; set; }
        public bool IsTrackable { get; set; }
        public double DeltaDistance { get; set; }
        public double DeltaTime { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime DeviceCreatedOn { get; set; }

        // Related entities by their IDs
        public int AddressId { get; set; }
        public int RouteStepId { get; set; }
        public int LastEtaDetailId { get; set; }
    }
}
