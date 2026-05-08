using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class Customer
    {
        [JsonProperty("Id")]
        public string Id { get; set; }

        [JsonProperty("SyncToken")]
        public string SyncToken { get; set; }

        [JsonProperty("DisplayName")]
        public string DisplayName { get; set; }

        [JsonProperty("GivenName")]
        public string GivenName { get; set; }

        [JsonProperty("FamilyName")]
        public string FamilyName { get; set; }

        [JsonProperty("CompanyName")]
        public string CompanyName { get; set; }

        [JsonProperty("Taxable")]
        public bool Taxable { get; set; }

        [JsonProperty("TaxExemptionId")]
        public string TaxExemptionId { get; set; }

        [JsonProperty("TaxId")]
        public string TaxId { get; set; }

        [JsonProperty("PrimaryEmailAddr.Address")]
        public string Email { get; set; }

        [JsonProperty("PrimaryPhone.FreeFormNumber")]
        public string Mobile { get; set; }

        [JsonProperty("BillAddr")]
        public Address Address { get; set; }
    }
}
