using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class LastEtaDetail
    {
        [Key]
        public int LastEtaDetailId { get; set; }
        public int GpsId { get; set; }
        [ForeignKey("GpsId")]
        public Gps Gps { get; set; }
    }
}
