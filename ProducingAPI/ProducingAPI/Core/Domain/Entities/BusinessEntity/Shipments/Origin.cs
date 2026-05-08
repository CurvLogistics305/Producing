using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments
{
    public class Origin
    {
        [Key]
        public int OriginId { get; set; }
        public string Name { get; set; }
        public string TimeZone { get; set; }

        public int AddressId { get; set; }
        [ForeignKey("AddressId")]
        public Address Address { get; set; }
    }
}
