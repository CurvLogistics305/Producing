using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class WebAddr
    {
        [JsonProperty("URI")]
        public string URI { get; set; }
    }
}
