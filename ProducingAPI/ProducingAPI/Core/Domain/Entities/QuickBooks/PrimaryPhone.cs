using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class PrimaryPhone
    {
        [JsonProperty("FreeFormNumber")]
        public string FreeFormNumber { get; set; }
    }
}
