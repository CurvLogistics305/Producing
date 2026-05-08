using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle
{
    public class VIN
    {
        [Key]
        public int VINId { get; set; }

        public string VinNumber { get; set; }  // Represents "vin"
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }

        public ICollection<Measurement> Measurements { get; set; }

        public int MonetaryValueId { get; set; }
        [ForeignKey("MonetaryValueId")]
        public MonetaryValue MonetaryValue { get; set; }
    }
}
//public int LengthId { get; set; }
//[ForeignKey("LengthId")]
//public Measurement Length { get; set; }

//public int WidthId { get; set; }
//[ForeignKey("WidthId")]
//public Measurement Width { get; set; }

//public int HeightId { get; set; }
//[ForeignKey("HeightId")]
//public Measurement Height { get; set; }

//public int WheelbaseId { get; set; }
//[ForeignKey("WheelbaseId")]
//public Measurement Wheelbase { get; set; }

//public int WeightId { get; set; }
//[ForeignKey("WeightId")]
//public Measurement Weight { get; set; }
// Collection of measurements with different types