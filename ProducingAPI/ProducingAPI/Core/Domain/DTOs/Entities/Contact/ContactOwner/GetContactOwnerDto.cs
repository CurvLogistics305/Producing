using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactOwner
{
    public class GetContactOwnerDto
    {
        public int ContactOwnerId { get; set; }
        public string Name { get; set; }

        public int ContactInfoId { get; set; }
        public GetContactInfoDto ContactInfo { get; set; }
    }
}
