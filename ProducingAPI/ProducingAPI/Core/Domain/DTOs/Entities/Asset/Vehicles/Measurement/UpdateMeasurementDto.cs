namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.Measurement
{
    public class UpdateMeasurementDto
    {
        public string Type { get; set; }
        public int VINId { get; set; }
        public double Value { get; set; }
        public string Unit { get; set; }
    }
}
