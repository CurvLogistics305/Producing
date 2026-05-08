using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Accounts;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactInfo;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.ContactOwner;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email;
using ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerContact;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerRole;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerStatus;
using ProducingAPI.Core.Domain.Enums;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer
{
    public class GetCustomerDto : BaseEntityDto
    {
        public int CustomerId { get; set; }
        public string Name { get; set; }

        public List<int> RoleIds { get; set; } = [];
        public List<GetCustomerRoleDto> Roles { get; set; } = [];

        public string TaxId { get; set; }

        public decimal? Balance { get; set; } = 0;

        public int CustomerStatusId { get; set; }
        public GetCustomerStatusDto CustomerStatus { get; set; }

        public bool PaysUnloading { get; set; }
        public bool AutoInvoice { get; set; }
        public bool InvoiceWithoutDocument { get; set; }
        public string? ExtraInformation { get; set; }

        //public int CustomerContactId { get; set; }
        //public GetCustomerContactDto CustomerContact { get; set; }

        //public int ContactOwnerId { get; set; }
        //public GetContactOwnerDto ContactOwner { get; set; }

        public int? ParentAccountId { get; set; }
        public GetAccountDto ParentAccount { get; set; }

        //public int ContactInfoId { get; set; }
        //public GetContactInfoDto ContactInfo { get; set; }

        //public string CustomerPO { get; set; }
        public string ImageUrl { get; set; }

        //public string AuthorId { get; set; }
        //public GetUserDto CreatedBy { get; set; }

        //public string UpdateAuthorId { get; set; }
        //public GetUserDto UpdatedBy { get; set; }

        //public DateTime CreatedDate { get; set; }
        //public DateTime LastUpdatedOn { get; set; }

        public List<GetCustomerContactDto> CustomerContacts { get; set; } = [];

        public List<int> ContactInfoIds { get; set; } = [];
        public List<GetContactInfoDto> ContactInfos { get; set; } = [];

        public List<int> AddressIds { get; set; }
        public List<GetAddressDto> Addresses { get; set; } = [];
        
        public List<int> EmailIds { get; set; }
        public List<GetEmailDto> Emails { get; set; } = [];

        public List<int> PhoneIds { get; set; }
        public List<GetPhoneDto> Phones { get; set; } = [];

        public ICollection<int> CustomerContactIds { get; set; }
        public ICollection<int> CommissionIds { get; set; }
        public ICollection<int> CustomerGroupIds { get; set; }
        public ICollection<int> BillingIds { get; set; }
        public ICollection<int> AllowedCurrencyIds { get; set; }
    }
}
