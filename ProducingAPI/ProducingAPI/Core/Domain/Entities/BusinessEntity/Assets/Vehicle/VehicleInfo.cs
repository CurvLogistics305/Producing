using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle
{
    public class VehicleInfo
    {
        [Key]
        public int VehicleInfoId { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string Size { get; set; }
        public string Class { get; set; }
        public string Color { get; set; }
        public int Weight { get; set; }

        public int VINId { get; set; }
        [ForeignKey("VINId")]
        public VIN VIN { get; set; }
    }
}
