using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation
{
    public class ContactOwner
    {
        [Key]
        public int ContactOwnerId { get; set; }
        public string Name { get; set; }

        public int ContactInfoId { get; set; }
        [ForeignKey("ContactInfoId")]
        public ContactInfo ContactInfo { get; set; }
    }
}
