using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class QuickBooksResponse
    {
        [JsonProperty("CompanyInfo")]
        public CompanyInfo CompanyInfo { get; set; }

        [JsonProperty("time")]
        public string Time { get; set; }
    }
}
