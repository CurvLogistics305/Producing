namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.Measurement
{
    public class GetMeasurementDto
    {
        public int MeasurementId { get; set; }
        public string Type { get; set; }
        public int VINId { get; set; }
        public double Value { get; set; }
        public string Unit { get; set; }
    }
}
