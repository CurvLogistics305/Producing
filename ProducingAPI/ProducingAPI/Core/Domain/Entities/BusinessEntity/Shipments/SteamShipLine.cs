using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class SteamShipLine
    {
        [Key]
        public int SteamShipLineId { get; set; }
        public string Scac { get; set; }
        public string Name { get; set; }
    }
}
