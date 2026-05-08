using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle
{
    public class Measurement
    {
        [Key]
        public int MeasurementId { get; set; }
        public string Type { get; set; }

        // Foreign key to VIN
        public int VINId { get; set; }
        [ForeignKey("VINId")]
        public VIN VIN { get; set; }

        public double Value { get; set; }
        public string Unit { get; set; }  // Example: "in", "lb"
    }
}
