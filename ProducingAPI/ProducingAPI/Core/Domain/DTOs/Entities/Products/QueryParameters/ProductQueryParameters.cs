using ProducingAPI.Core.Domain.DTOs.QueryParameters;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Products.QueryParameters
{
    public class ProductQueryParameters : PagedQueryParametersBase
    {
        public string CustomId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public int? ProductStatusId { get; set; }
        public int? CategoryId { get; set; }
        public int? CountryId { get; set; }
        public string Identification { get; set; } = string.Empty;
        public string LotNumber { get; set; } = string.Empty;
        public string ShippingName { get; set; } = string.Empty;
        public string LineItemNumber { get; set; } = string.Empty;
        public string Nmfc { get; set; } = string.Empty;
        public string NmfcSub { get; set; } = string.Empty;
        public string Ref { get; set; } = string.Empty;
        public string HazardClass { get; set; } = string.Empty;
        public bool? HasExceptions { get; set; }
        public string PackingGroup { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public decimal? TotalValue { get; set; }
        public string CatchWeightType { get; set; } = string.Empty;
        public bool? IsOrganicCertified { get; set; }
        public bool? OrganicCertificationVerified { get; set; }
    }
}
