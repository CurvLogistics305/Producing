namespace ProducingAPI.Core.Domain.DTOs.Entities.Asset.Vehicles.VehicleInfo
{
    public class GetVehicleInfoDto
    {
        public int VehicleInfoId { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string Size { get; set; }
        public string Class { get; set; }
        public string Color { get; set; }
        public int Weight { get; set; }
        public int VINId { get; set; }
    }
}
