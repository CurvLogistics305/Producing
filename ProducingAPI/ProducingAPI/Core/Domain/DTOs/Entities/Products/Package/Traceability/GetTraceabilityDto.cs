namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Package.Traceability
{
    public class GetTraceabilityDto
    {
        public int TraceabilityId { get; set; }
        public string BaseIdName { get; set; }
        public string AltBaseIdName { get; set; }
        public string SecondaryIdName { get; set; }
        public string AltSecondaryIdName { get; set; }
        public string TertiaryIdName { get; set; }
        public string AltTertiaryIdName { get; set; }
    }
}
