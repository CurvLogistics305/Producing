using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers
{
    public class CarrierContact
    {
        [Key]
        public int CarrierContactId { get; set; }
        public string Name { get; set; }

        public int CarrierId { get; set; }
        public Carrier Carrier { get; set; }

        public int ContactInfoId { get; set; }
        [ForeignKey("ContactInfoId")]
        public ContactInfo ContactInfo { get; set; }
    }
}
