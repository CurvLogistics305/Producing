using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class CompanyInfo
    {
        [JsonProperty("Id")]
        public string Id { get; set; }

        [JsonProperty("CompanyName")]
        public string CompanyName { get; set; }

        [JsonProperty("LegalName")]
        public string LegalName { get; set; }

        [JsonProperty("CompanyAddr")]
        public CompanyAddr CompanyAddr { get; set; }

        [JsonProperty("CustomerCommunicationAddr")]
        public CustomerCommunicationAddr CustomerCommunicationAddr { get; set; }

        [JsonProperty("LegalAddr")]
        public LegalAddr LegalAddr { get; set; }

        [JsonProperty("CustomerCommunicationEmailAddr")]
        public CustomerCommunicationEmailAddr CustomerCommunicationEmailAddr { get; set; }

        [JsonProperty("PrimaryPhone")]
        public PrimaryPhone PrimaryPhone { get; set; }

        [JsonProperty("CompanyStartDate")]
        public string CompanyStartDate { get; set; }

        [JsonProperty("FiscalYearStartMonth")]
        public string FiscalYearStartMonth { get; set; }

        [JsonProperty("Country")]
        public string Country { get; set; }

        [JsonProperty("Email")]
        public Email Email { get; set; }

        [JsonProperty("WebAddr")]
        public WebAddr WebAddr { get; set; }

        [JsonProperty("SupportedLanguages")]
        public string SupportedLanguages { get; set; }

        [JsonProperty("NameValue")]
        public List<NameValue> NameValue { get; set; }

        [JsonProperty("Domain")]
        public string Domain { get; set; }

        [JsonProperty("Sparse")]
        public bool Sparse { get; set; }

        [JsonProperty("SyncToken")]
        public string SyncToken { get; set; }

        [JsonProperty("MetaData")]
        public MetaData MetaData { get; set; }
    }
}
