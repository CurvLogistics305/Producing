using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class CustomerQueryResponse
    {
        [JsonProperty("Customer")]
        public List<Customer> Customers { get; set; }
    }
}
