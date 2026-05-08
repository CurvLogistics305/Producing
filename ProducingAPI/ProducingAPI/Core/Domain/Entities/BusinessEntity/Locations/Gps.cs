using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations
{
    public class Gps
    {
        [Key]
        public int GpsId { get; set; }
        public double Lon { get; set; }
        public double Lat { get; set; }
    }
}
