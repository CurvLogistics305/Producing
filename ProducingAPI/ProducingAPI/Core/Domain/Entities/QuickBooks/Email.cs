using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class Email
    {
        [JsonProperty("Address")]
        public string Address { get; set; }
    }
}
