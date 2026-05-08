using ProducingAPI.Core.Domain.DTOs.Entities.Accounts;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounts.AccountDetail;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;

//using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
//using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactOwner;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;

using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;

//using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
//using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerContact;
using ProducingAPI.Core.Domain.Enums;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer
{
    public class CreateCompleteCustomerDto
    {
        // Customer-specific data
        public string Name { get; set; }
        public List<int> RoleIds { get; set; } = [];
        public string TaxId { get; set; }
        public int CustomerStatusId { get; set; }
        public bool PaysUnloading { get; set; }
        public bool AutoInvoice { get; set; }
        public bool InvoiceWithoutDocument { get; set; }
        public string? ExtraInformation { get; set; }
        public string CustomerPO { get; set; }
        public string ImageUrl { get; set; } // IFormFile instead of string for ImageUrl

        public string CreatedById { get; set; }

        // Related entities (composed DTOs)
        //public int ContactInfoId { get; set; }

        public List<int> ContactInfoIds { get; set; } = [];

        public List<int> AddressIds { get; set; }
        public List<GetAddressDto> Addresses { get; set; } = [];

        public List<int> EmailIds { get; set; }
        public List<GetEmailDto> Emails { get; set; } = [];

        public List<int> PhoneIds { get; set; }
        public List<GetPhoneDto> Phones { get; set; } = [];

        //public CreateCustomerContactDto CustomerContact { get; set; } = new CreateCustomerContactDto();
        //public CreateContactOwnerDto ContactOwner { get; set; } = new CreateContactOwnerDto();

        // Optional Account data
        public CreateAccountDto Account { get; set; }
        public CreateAccountDetailDto AccountDetail { get; set; }
    }
}
//public CreateContactInfoDto ContactInfo { get; set; } = new CreateContactInfoDto();

// Collections for related entities
//public List<CreateAddressDto> Addresses { get; set; } = [];
//public List<CreateEmailDto> Emails { get; set; } = [];
//public List<CreatePhoneDto> Phones { get; set; } = [];