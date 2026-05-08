using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CreditSupplierReference;
using ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.CustomerCreditStatus;
using ProducingAPI.Core.Domain.DTOs.Entities.Document;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication
{
    public class GetCustomerCreditApplicationDto : BaseEntityDto
    {
        public int CustomerCreditApplicationId { get; set; }

        public int? CustomerCreditStatusId { get; set; }
        public GetCustomerCreditStatusDto CustomerCreditStatus { get; set; }

        public int CustomerId { get; set; }
        public GetCustomerDto Customer { get; set; }

        // Link to Document (voided check, PDF, attachments)
        public int? DocumentId { get; set; }
        public GetDocumentDto Document { get; set; }

        // --- BUSINESS INFO ---
        public DateTime ApplicationDate { get; set; }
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

        // --- OWNERS / OFFICERS ---
        public string OwnerName { get; set; }
        public string Partner1Name { get; set; }
        public string Partner2Name { get; set; }
        public string President { get; set; }
        public string VicePresident { get; set; }
        public string Controller { get; set; }
        public string APSupervisor { get; set; }

        // --- BANK REFERENCE ---
        public string BankName { get; set; }
        public string BankAddress { get; set; }
        public string BankCity { get; set; }
        public string BankState { get; set; }
        public string BankPhone { get; set; }
        public string BankContactPerson { get; set; }
        public string BankAccountNumber { get; set; }

        // --- SUPPLIER REFERENCES ---
        public List<GetCreditSupplierReferenceDto> SupplierReferences { get; set; } = new();

        // --- TERMS ---
        public bool AgreedToTerms { get; set; }

        // --- AUTHORIZED SIGNATURE ---
        public string AuthorizedName { get; set; }
        public string AuthorizedTitle { get; set; }
        public string AuthorizedSignature { get; set; }

        // --- ACH / FUNDS TRANSFER ---
        public bool AchEnabled { get; set; }
        public string AchContactName { get; set; }
        public string AchContactPhone { get; set; }
        public string AchContactFax { get; set; }

        public string AchAccountType { get; set; }
        public string AchBankName { get; set; }
        public string AchBankAddress { get; set; }
        public string AchRoutingNumber { get; set; }
        public string AchAccountNumber { get; set; }
    }
}
