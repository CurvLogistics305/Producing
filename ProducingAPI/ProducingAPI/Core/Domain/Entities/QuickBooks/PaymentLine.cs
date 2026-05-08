using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class PaymentLine
    {
        [JsonProperty("Id")]
        public string Id { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("Amount")]
        public decimal Amount { get; set; }

        [JsonProperty("DetailType")]
        public string DetailType { get; set; }

        [JsonProperty("PaymentLineDetail")]
        public PaymentLineDetail PaymentLineDetail { get; set; }
    }
}
