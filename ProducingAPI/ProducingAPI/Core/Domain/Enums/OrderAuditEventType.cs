using System.Text.Json.Serialization;

namespace ProducingAPI.Core.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OrderAuditEventType
    {
        HeaderChanged = 1,
        LineChanged = 2,
        DocumentGenerated = 3,
        DocumentEmailed = 4
    }
}
