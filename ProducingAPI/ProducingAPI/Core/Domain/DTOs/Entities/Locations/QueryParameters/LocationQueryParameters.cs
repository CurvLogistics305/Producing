using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Locations.QueryParameters
{
    public class LocationQueryParameters : PagedQueryParametersBase
    {
        public string Name { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string LoCode { get; set; }
        public bool? CrossDock { get; set; }
        public bool? ColdStorage { get; set; }
        public bool? Warehouse { get; set; }

        public DateTime? CreatedDateFrom { get; set; }
        public DateTime? CreatedDateTo { get; set; }
    }
}
