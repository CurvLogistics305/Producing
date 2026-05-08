using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class TaxCodeRef
    {
        [JsonProperty("value")]
        public string Value { get; set; }
    }
}
