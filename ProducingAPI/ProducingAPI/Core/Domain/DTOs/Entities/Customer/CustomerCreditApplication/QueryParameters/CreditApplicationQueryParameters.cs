using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Customer.CustomerCreditApplication.QueryParameters
{
    public class CreditApplicationQueryParameters : PagedQueryParametersBase
    {
        public int? CustomerId { get; set; }
        public int? CreditStatusId { get; set; }
        public DateTime? ApplicationDateFrom { get; set; }
        public DateTime? ApplicationDateTo { get; set; }
    }
}
