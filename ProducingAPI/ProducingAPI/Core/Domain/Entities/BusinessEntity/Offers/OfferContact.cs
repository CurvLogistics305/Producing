using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers
{
    public class OfferContact
    {
        [Key]
        public int OfferContactId { get; set; }
        public string Name { get; set; }

        public int ContactInfoId { get; set; }
        [ForeignKey("ContactInfoId")]
        public ContactInfo ContactInfo { get; set; }
    }
}
