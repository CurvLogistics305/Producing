using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers.CustomerCredit
{
    public class CustomerCreditApplication : BaseEntity
    {
        [Key]
        public int CustomerCreditApplicationId { get; set; }

        public int? CustomerCreditStatusId { get; set; }
        [ForeignKey(nameof(CustomerCreditStatusId))]
        public CustomerCreditStatus CustomerCreditStatus { get; set; }

        // Link to Customer
        public int CustomerId { get; set; }
        [ForeignKey(nameof(CustomerId))]
        public Customer Customer { get; set; }

        // Link to Document (files stored via AppFiles)
        public int? DocumentId { get; set; }
        [ForeignKey(nameof(DocumentId))]
        public Document Document { get; set; }

        // --- BUSINESS INFO ---
        public DateTime ApplicationDate { get; set; }
        public string CompanyName { get; set; }
        public string BusinessAddress { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string PhoneNumber { get; set; }
        public string FaxNumber { get; set; }
        public string EIN { get; set; }   // SSN/TAX ID from ACH form

        public string BusinessType { get; set; } // Proprietorship/Partnership/Corporation/LLC checkbox UI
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
        public ICollection<CreditSupplierReference> SupplierReferences { get; set; } = [];

        // --- CREDIT TERMS ACKNOWLEDGMENT ---
        public bool AgreedToTerms { get; set; }

        // --- AUTHORIZED SIGNATURE ---
        public string AuthorizedName { get; set; }
        public string AuthorizedTitle { get; set; }
        public string AuthorizedSignature { get; set; } // typed name or signature URL

        // --- ACH / FUNDS TRANSFER AUTH ---
        public bool AchEnabled { get; set; }
        public string AchContactName { get; set; }
        public string AchContactPhone { get; set; }
        public string AchContactFax { get; set; }

        public string AchAccountType { get; set; } // Checking/Savings/Factor

        public string AchBankName { get; set; }
        public string AchBankAddress { get; set; }
        public string AchRoutingNumber { get; set; }
        public string AchAccountNumber { get; set; }
    }
}
