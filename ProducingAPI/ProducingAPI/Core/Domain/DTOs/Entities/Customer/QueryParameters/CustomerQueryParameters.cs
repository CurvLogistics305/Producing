using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.QueryParameters
{
    public class CustomerQueryParameters : PagedQueryParametersBase
    {
        public string Name { get; set; } = string.Empty;
        public int? CustomerStatusId { get; set; }
        //public string CustomerPO { get; set; } = string.Empty;
        public string TaxId { get; set; } = string.Empty;
        public int? CountryId { get; set; }
    }
}
