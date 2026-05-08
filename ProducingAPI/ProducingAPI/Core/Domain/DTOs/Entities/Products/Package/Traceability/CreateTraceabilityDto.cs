namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.Packages.Traceability
{
    public class CreateTraceabilityDto
    {
        public string BaseIdName { get; set; }
        public string AltBaseIdName { get; set; }
        public string SecondaryIdName { get; set; }
        public string AltSecondaryIdName { get; set; }
        public string TertiaryIdName { get; set; }
        public string AltTertiaryIdName { get; set; }
    }
}
