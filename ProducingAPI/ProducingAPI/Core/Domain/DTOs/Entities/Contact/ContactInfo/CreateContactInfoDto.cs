namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo
{
    public class CreateContactInfoDto
    {
        public string Name { get; set; }
        public string? Title { get; set; }
        public string? NickName { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public string CreatedById { get; set; }
    }
}
// Collections of related entities
//public ICollection<int> AddressIds { get; set; }
//public ICollection<int> EmailIds { get; set; }
//public ICollection<int> PhoneIds { get; set; }