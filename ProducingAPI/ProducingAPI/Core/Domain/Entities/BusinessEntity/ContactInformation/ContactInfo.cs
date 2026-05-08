using ProducingAPI.Core.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation
{
    public class ContactInfo : BaseEntity
    {
        [Key]
        public int ContactInfoId { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Title { get; set; }
        public string? NickName { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public ICollection<Address> Addresses { get; set; }
        public ICollection<Email> Emails { get; set; }
        public ICollection<Phone> Phones { get; set; }
    }
}
//[Required]
//[EmailAddress]
//public int EmailId { get; set; }

//[ForeignKey("EmailId")]
//public Email Email { get; set; }

////[Required]
////[Phone]
//public int PhoneId { get; set; }

//[ForeignKey("PhoneId")]
//public Phone Phone { get; set; }

//public int AddressId { get; set; }
//[ForeignKey("AddressId")]
//public Address Address { get; set; }