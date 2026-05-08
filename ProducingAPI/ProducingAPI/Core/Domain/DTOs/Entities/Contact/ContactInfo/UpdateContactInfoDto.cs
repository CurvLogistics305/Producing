using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo
{
    public class UpdateContactInfoDto : BaseEntityDto
    {
        public string? Name { get; set; }
        public string? Title { get; set; }
        public string? NickName { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
