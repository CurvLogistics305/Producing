namespace ProducingAPI.Core.Domain.DTOs.Entities.Shipments.ShipmentLocationTracking
{
    public class GetShipmentLocationTrackingDto
    {
        public int ShipmentLocationTrackingId { get; set; }
        public string ProviderName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string TrackingIdentifierType { get; set; }
        public string TrackingIdentifierValue { get; set; }
        public int Speed { get; set; }
        public string SpeedUOM { get; set; }
        public int Odometer { get; set; }
        public string OdometerUOM { get; set; }
        public int Temperature { get; set; }
        public string TemperatureUOM { get; set; }
        public DateTime PingDateTime { get; set; }
    }
}
