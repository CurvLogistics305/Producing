namespace ProducingAPI.Core.Domain.DTOs.QueryParameters
{
    public abstract class PagedQueryParametersBase
    {
        public string SearchTerm { get; set; } = string.Empty;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;

        public string SortBy { get; set; } = "CreatedDate";
        public string SortDirection { get; set; } = "desc";
    }
}
