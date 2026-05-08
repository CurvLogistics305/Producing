using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class Destination
    {
        [Key]
        public int DestinationId { get; set; }

        public string Name { get; set; }
        public string Location { get; set; }
        public string TimeZone { get; set; }

        public int LastFreeDayId { get; set; }
        [ForeignKey("LastFreeDayId")]
        public LastFreeDay LastFreeDay { get; set; }

        public int ShipmentDateId { get; set; }
        [ForeignKey("ShipmentDateId")]
        public ShipmentStartDate Eta { get; set; }
        public int AddressId { get; set; }
        [ForeignKey("AddressId")]
        public Address Address { get; set; }
    }   
}
