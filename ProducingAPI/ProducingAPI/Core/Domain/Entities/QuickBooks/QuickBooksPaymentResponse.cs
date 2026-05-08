using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class QuickBooksPaymentResponse
    {
        [JsonProperty("QueryResponse")]
        public PaymentQueryResponse QueryResponse { get; set; }

        [JsonProperty("time")]
        public string Time { get; set; }
    }
}
