using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class PaymentLineDetail
    {
        [JsonProperty("TotalAmt")]
        public decimal TotalAmt { get; set; }

        [JsonProperty("CurrencyRef")]
        public CurrencyRef CurrencyRef { get; set; }
    }
}
