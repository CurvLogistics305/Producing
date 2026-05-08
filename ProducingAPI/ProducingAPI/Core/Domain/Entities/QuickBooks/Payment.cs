using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class Payment
    {
        [JsonProperty("Id")]
        public string Id { get; set; }

        [JsonProperty("SyncToken")]
        public string SyncToken { get; set; }

        [JsonProperty("TxnDate")]
        public DateTime PaymentDate { get; set; }

        [JsonProperty("TotalAmt")]
        public decimal Amount { get; set; }

        [JsonProperty("Currency")]
        public string Currency { get; set; }

        [JsonProperty("Line")]
        public List<PaymentLine> Line { get; set; }
    }
}
