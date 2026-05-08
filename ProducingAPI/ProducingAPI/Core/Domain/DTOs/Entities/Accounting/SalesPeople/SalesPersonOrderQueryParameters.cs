namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounting.SalesPeople
{
    public class SalesPersonOrderQueryParameters
    {
        public string UserId { get; set; } = string.Empty;
        public string Scope { get; set; } = "created";
        public int? StatusId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 15;
        public string SortBy { get; set; } = "shipDate";
        public string SortDirection { get; set; } = "desc";
    }
}
