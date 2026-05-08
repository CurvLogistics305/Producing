using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.User.QueryParameters
{
    public class SalesPeopleQueryParameters : PagedQueryParametersBase
    {
        public bool? IsActive { get; set; }
    }
}
