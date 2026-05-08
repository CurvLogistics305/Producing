using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class CustomerCommunicationEmailAddr
    {
        [JsonProperty("Address")]
        public string Address { get; set; }
    }
}
