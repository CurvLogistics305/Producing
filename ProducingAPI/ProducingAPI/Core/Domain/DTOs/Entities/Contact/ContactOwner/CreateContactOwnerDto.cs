namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactOwner
{
    public class CreateContactOwnerDto
    {
        public string Name { get; set; }
        public int ContactInfoId { get; set; }  // Reference to existing ContactInfo
    }
}
