using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.Enums;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer
{
    public class UpdateCustomerDto : BaseEntityDto
    {
        public string Name { get; set; }
        public List<int> RoleIds { get; set; } = [];
        public string TaxId { get; set; }
        public int CustomerStatusId { get; set; }
        public bool PaysUnloading { get; set; }
        public bool AutoInvoice { get; set; }
        public bool InvoiceWithoutDocument { get; set; }
        public string? ExtraInformation { get; set; }
        //public int CustomerContactId { get; set; }
        //public int ContactOwnerId { get; set; }
        public int? ParentAccountId { get; set; }
        //public int ContactInfoId { get; set; }
        //public string CustomerPO { get; set; }
        public string ImageUrl { get; set; }

        // OPTIONAL (for later): allow updating which contacts are attached:
        public List<int> ContactInfoIds { get; set; } = [];

        public List<int> AddressIds { get; set; } = [];
        public List<int> EmailIds { get; set; } = [];
        public List<int> PhoneIds { get; set; } = [];
        //public ICollection<int> CommissionIds { get; set; }
        //public ICollection<int> CustomerGroupIds { get; set; }
        //public ICollection<int> BillingIds { get; set; }
        //public ICollection<int> AllowedCurrencyIds { get; set; }
    }
}
