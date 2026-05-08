using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class PaymentQueryResponse
    {
        [JsonProperty("Payment")]
        public List<Payment> Payments { get; set; }
    }

}
