using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class CustomerRef
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
