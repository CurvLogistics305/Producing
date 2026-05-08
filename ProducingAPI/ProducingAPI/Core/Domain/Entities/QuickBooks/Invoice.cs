using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class Invoice
    {
        [JsonProperty("Id")]
        public string Id { get; set; }

        [JsonProperty("SyncToken")]
        public string SyncToken { get; set; }

        [JsonProperty("DocNumber")]
        public string DocNumber { get; set; }

        [JsonProperty("TxnDate")]
        public DateTime InvoiceDate { get; set; }

        [JsonProperty("TotalAmt")]
        public decimal TotalAmount { get; set; }

        [JsonProperty("Balance")]
        public decimal Balance { get; set; }

        [JsonProperty("Currency")]
        public string Currency { get; set; }

        [JsonProperty("CustomerRef")]
        public CustomerRef CustomerRef { get; set; }

        [JsonProperty("Line")]
        public List<InvoiceLine> Line { get; set; }
    }
}
