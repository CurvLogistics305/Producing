namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.VIN
{
    public class GetVinDto
    {
        public int VINId { get; set; }
        public string VinNumber { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        // Related entities by their IDs
        public int MonetaryValueId { get; set; }
        public ICollection<int> MeasurementIds { get; set; }
    }
}
