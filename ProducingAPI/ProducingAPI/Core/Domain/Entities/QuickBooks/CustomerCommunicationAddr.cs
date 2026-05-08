using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class CustomerCommunicationAddr
    {
        [JsonProperty("Id")]
        public string Id { get; set; }

        [JsonProperty("Line1")]
        public string Line1 { get; set; }

        [JsonProperty("City")]
        public string City { get; set; }

        [JsonProperty("Country")]
        public string Country { get; set; }

        [JsonProperty("CountrySubDivisionCode")]
        public string CountrySubDivisionCode { get; set; }

        [JsonProperty("PostalCode")]
        public string PostalCode { get; set; }
    }
}
