namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.VIN
{
    public class UpdateVinDto
    {
        public string VinNumber { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        // Related entity by its ID
        public int MonetaryValueId { get; set; }
    }
}
