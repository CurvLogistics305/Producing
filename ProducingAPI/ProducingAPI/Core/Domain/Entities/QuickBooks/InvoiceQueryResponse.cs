using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class InvoiceQueryResponse
    {
        [JsonProperty("Invoice")]
        public List<Invoice> Invoices { get; set; }
    }
}
