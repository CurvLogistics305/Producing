using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class ShipmentLocationTracking
    {
        [Key]
        public int ShipmentLocationTrackingId { get; set; }

        public string ProviderName { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string TrackingIdentifierType { get; set; }
        public string TrackingIdentifierValue { get; set; }

        public int Speed { get; set; }
        public string SpeedUOM { get; set; }  // Unit of measurement for speed (e.g., KPH)

        public int Odometer { get; set; }
        public string OdometerUOM { get; set; }  // Unit of measurement for odometer (e.g., M for miles)

        public int Temperature { get; set; }
        public string TemperatureUOM { get; set; }  // Unit of measurement for temperature (e.g., C for Celsius)

        public DateTime PingDateTime { get; set; }
    }
}
