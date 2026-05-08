using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class QuickBooksCustomerResponse
    {
        [JsonProperty("QueryResponse")]
        public CustomerQueryResponse QueryResponse { get; set; }

        [JsonProperty("time")]
        public string Time { get; set; }
    }
}
