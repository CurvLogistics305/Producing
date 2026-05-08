namespace ProducingAPI.Core.Domain.DTOs.Entities.Temperatures
{
    public class UpdateTemperatureDto
    {
        public string TemperatureName { get; set; }
        public decimal Temp { get; set; }
        public string Unit { get; set; }
        public double Max { get; set; }
        public double Min { get; set; }
        public int TemperatureStatusId { get; set; }
    }
}
