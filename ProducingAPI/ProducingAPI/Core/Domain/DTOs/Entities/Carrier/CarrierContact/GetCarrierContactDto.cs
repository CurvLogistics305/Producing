using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier.CarrierContact
{
    public class GetCarrierContactDto
    {
        public int CarrierContactId { get; set; }
        public string Name { get; set; }

        public int CarrierId { get; set; }

        public int ContactInfoId { get; set; }
        public GetContactInfoDto ContactInfo { get; set; }
    }
}
