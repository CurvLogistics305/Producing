using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditSupplierReference;

namespace ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditApplication.DTOs
{
    public class CustomerCreditApplicationTemplateDataDto
    {
        // Header
        public DateTime ApplicationDate { get; set; }

        // Business Info
        public string CompanyName { get; set; }
        public string BusinessAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string PhoneNumber { get; set; }
        public string FaxNumber { get; set; }
        public string EIN { get; set; }

        public string BusinessType { get; set; }
        public string ParentCompany { get; set; }
        public int YearEstablished { get; set; }
        public string TypeOfBusiness { get; set; }

        public decimal EstimatedMonthlyPurchases { get; set; }
        public decimal CreditAmountRequested { get; set; }

        public string AccountsPayableContact { get; set; }
        public string InvoiceEmail { get; set; }

        // Owners / Officers
        public string OwnerName { get; set; }
        public string Partner1Name { get; set; }
        public string Partner2Name { get; set; }
        public string President { get; set; }
        public string VicePresident { get; set; }
        public string Controller { get; set; }
        public string APSupervisor { get; set; }

        // Bank Reference
        public string BankName { get; set; }
        public string BankAddress { get; set; }
        public string BankCity { get; set; }
        public string BankState { get; set; }
        public string BankPhone { get; set; }
        public string BankContactPerson { get; set; }
        public string BankAccountNumber { get; set; }

        // Supplier References
        public List<GetCreditSupplierReferenceDto> SupplierReferences { get; set; } = new();

        // Authorization
        public string AuthorizedName { get; set; }
        public string AuthorizedTitle { get; set; }
        public string AuthorizedSignature { get; set; }
    }
}
