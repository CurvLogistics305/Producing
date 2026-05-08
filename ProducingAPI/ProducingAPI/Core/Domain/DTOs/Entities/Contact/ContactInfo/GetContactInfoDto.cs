using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo
{
    public class GetContactInfoDto : BaseEntityDto
    {
        public int ContactInfoId { get; set; }
        public string Name { get; set; }
        public string? Title { get; set; }
        public string? NickName { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public List<GetAddressDto> Addresses { get; set; }
        public List<GetEmailDto> Emails { get; set; }
        public List<GetPhoneDto> Phones { get; set; }

        public ICollection<int> AddressIds { get; set; }
        public ICollection<int> EmailIds { get; set; }
        public ICollection<int> PhoneIds { get; set; }
    }
}
