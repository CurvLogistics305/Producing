using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Reports.QueryParameters
{
    public class ReportQueryParameters : PagedQueryParametersBase
    {
        public string Category { get; set; }
        public bool? IsActive { get; set; }
    }
}
