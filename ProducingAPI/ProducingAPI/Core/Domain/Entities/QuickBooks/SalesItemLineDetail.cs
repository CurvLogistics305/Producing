using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class SalesItemLineDetail
    {
        [JsonProperty("ItemRef")]
        public ItemRef ItemRef { get; set; }

        [JsonProperty("UnitPrice")]
        public decimal UnitPrice { get; set; }

        [JsonProperty("Qty")]
        public decimal Quantity { get; set; }

        [JsonProperty("TaxCodeRef")]
        public TaxCodeRef TaxCodeRef { get; set; }
    }
}
