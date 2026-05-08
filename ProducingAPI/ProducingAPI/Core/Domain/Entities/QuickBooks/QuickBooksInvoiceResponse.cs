using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class QuickBooksInvoiceResponse
    {
        [JsonProperty("QueryResponse")]
        public InvoiceQueryResponse QueryResponse { get; set; }

        [JsonProperty("time")]
        public string Time { get; set; }
    }
}
