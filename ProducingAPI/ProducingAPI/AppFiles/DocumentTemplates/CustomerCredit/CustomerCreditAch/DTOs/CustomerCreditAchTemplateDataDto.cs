namespace ProducingAPI.AppFiles.DocumentTemplates.CustomerCredit.CustomerCreditAch.DTOs
{
    public class CustomerCreditAchTemplateDataDto
    {
        // Header
        public string CompanyName { get; set; }

        // Identification
        public string TaxIdOrEin { get; set; }

        // Contact
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string ContactFax { get; set; }

        // Account
        public string AccountType { get; set; } // Checking / Saving / Factor
        public string BankName { get; set; }
        public string BankAddress { get; set; }
        public string RoutingNumber { get; set; }
        public string AccountNumber { get; set; }

        // Authorization
        public string AuthorizedName { get; set; }
        public string AuthorizedTitle { get; set; }
    }
}
