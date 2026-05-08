using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerContact
{
    public class GetCustomerContactDto
    {
        public int CustomerContactId { get; set; }
        public string Name { get; set; }

        //NOTE: Missing Customer part?

        public int ContactInfoId { get; set; }
        public GetContactInfoDto ContactInfo { get; set; }
    }
}
