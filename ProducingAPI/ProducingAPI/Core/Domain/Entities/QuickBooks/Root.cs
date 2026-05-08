using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class Root
    {
        [JsonProperty("CompanyInfo")]
        public CompanyInfo CompanyInfo { get; set; }

        [JsonProperty("time")]
        public DateTime Time { get; set; }
    }
}
