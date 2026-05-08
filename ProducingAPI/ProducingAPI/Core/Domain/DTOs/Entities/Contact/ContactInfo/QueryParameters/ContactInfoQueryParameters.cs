using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo.QueryParameters
{
    public class ContactInfoQueryParameters : PagedQueryParametersBase
    {
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string NickName { get; set; } = string.Empty;
        //public DateTime? DateOfBirth { get; set; } = null;
        public DateTime? DateOfBirthFrom { get; set; }
        public DateTime? DateOfBirthTo { get; set; }

        // Additional parameters can be added here as needed (Email, Phone, Address)
    }
}
