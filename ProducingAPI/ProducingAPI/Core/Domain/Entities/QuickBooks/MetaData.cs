using Newtonsoft.Json;

namespace ProducingAPI.Core.Domain.Entities.QuickBooks
{
    public class MetaData
    {
        [JsonProperty("CreateTime")]
        public string CreateTime { get; set; }

        [JsonProperty("LastUpdatedTime")]
        public string LastUpdatedTime { get; set; }
    }
}
