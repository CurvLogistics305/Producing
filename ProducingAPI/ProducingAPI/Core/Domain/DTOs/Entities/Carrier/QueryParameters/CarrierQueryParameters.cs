using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Carrier.QueryParameters
{
    public class CarrierQueryParameters : PagedQueryParametersBase
    {
        public string Name { get; set; } = string.Empty;
        public int? CarrierStatusId { get; set; }
        public string FederalEIN { get; set; } = string.Empty;
        public string Arb { get; set; } = string.Empty;
        public string McNumber { get; set; } = string.Empty;
        public string DotNumber { get; set; } = string.Empty;
        public string VatNumber { get; set; } = string.Empty;
    }
}
